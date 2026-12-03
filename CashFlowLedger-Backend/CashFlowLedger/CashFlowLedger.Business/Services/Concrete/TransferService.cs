using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using CashFlowLedger.Business.DTOs.Transactions;
using CashFlowLedger.Business.DTOs.Transfers;
using CashFlowLedger.Business.Exceptions;
using CashFlowLedger.Business.Services.Abstract;
using CashFlowLedger.DataAccess.Repositories.Abstract;
using CashFlowLedger.DataAccess.UnitOfWorks;
using CashFlowLedger.Entities.Concrete;
using CashFlowLedger.Entities.Enums;
using Microsoft.Extensions.Logging;

namespace CashFlowLedger.Business.Services.Concrete
{
    public class TransferService : ITransferService
    {
        private const int CreatedStatusCode = 201;

        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILedgerEntryRepository _ledgerEntryRepository;
        private readonly IIdempotencyRecordRepository _idempotencyRecordRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TransferService> _logger;

        public TransferService(
            IAccountRepository accountRepository,
            ITransactionRepository transactionRepository,
            ILedgerEntryRepository ledgerEntryRepository,
            IIdempotencyRecordRepository idempotencyRecordRepository,
            IUnitOfWork unitOfWork,
            ILogger<TransferService> logger)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _ledgerEntryRepository = ledgerEntryRepository;
            _idempotencyRecordRepository = idempotencyRecordRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<TransactionResponse> CreateTransferAsync(Guid userId, string idempotencyKey, TransferRequest request)
        {
            try
            {
                return await CreateTransferCoreAsync(userId, idempotencyKey, request);
            }
            catch (BusinessException exception)
            {
                _logger.LogWarning("Transfer reddedildi. Durum {StatusCode}. {Reason}", exception.StatusCode, exception.Message);
                throw;
            }
        }

        private async Task<TransactionResponse> CreateTransferCoreAsync(Guid userId, string idempotencyKey, TransferRequest request)
        {
            var key = idempotencyKey?.Trim() ?? string.Empty;
            var sourceNumber = request.SourceAccountNumber.Trim();
            var targetNumber = request.TargetAccountNumber.Trim();
            var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            ValidateRequest(key, sourceNumber, targetNumber, request.Amount);

            var requestHash = ComputeRequestHash(sourceNumber, targetNumber, request.Amount, description);

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _idempotencyRecordRepository.LockKeyAsync(userId, key);

                var existingRecord = await _idempotencyRecordRepository.GetAsync(userId, key);
                if (existingRecord != null)
                {
                    if (existingRecord.RequestHash != requestHash)
                    {
                        throw new BusinessException(409, "Bu Idempotency-Key farklı bir istek için kullanılmış.");
                    }

                    var previousResponse = await BuildResponseAsync(existingRecord.TransactionId!.Value);
                    await _unitOfWork.CommitAsync();
                    _logger.LogInformation("Transfer daha önce tamamlanmıştı. İşlem {TransactionId}.", previousResponse.TransactionId);
                    return previousResponse;
                }

                var lockedAccounts = await _accountRepository.GetByAccountNumbersForUpdateAsync(sourceNumber, targetNumber);
                var source = lockedAccounts.FirstOrDefault(a => a.AccountNumber == sourceNumber);
                var target = lockedAccounts.FirstOrDefault(a => a.AccountNumber == targetNumber);

                if (source == null || source.UserId != userId)
                {
                    throw new BusinessException(404, "Gönderen hesap bulunamadı.");
                }

                if (source.Status != AccountStatus.Active)
                {
                    throw new BusinessException(422, "Gönderen hesap aktif değil.");
                }

                if (target == null)
                {
                    throw new BusinessException(404, "Alıcı hesap bulunamadı.");
                }

                if (target.Status != AccountStatus.Active)
                {
                    throw new BusinessException(422, "Alıcı hesap aktif değil.");
                }

                if (source.Balance < request.Amount)
                {
                    throw new BusinessException(422, "Yetersiz bakiye.");
                }

                var now = DateTime.UtcNow;

                source.Balance -= request.Amount;
                target.Balance += request.Amount;

                var transaction = new Transaction
                {
                    Id = Guid.NewGuid(),
                    SourceAccountId = source.Id,
                    TargetAccountId = target.Id,
                    Amount = request.Amount,
                    Status = TransactionStatus.Completed,
                    Description = description,
                    CreatedAt = now
                };

                await _transactionRepository.AddAsync(transaction);

                await _ledgerEntryRepository.AddAsync(new LedgerEntry
                {
                    Id = Guid.NewGuid(),
                    TransactionId = transaction.Id,
                    AccountId = source.Id,
                    Amount = -request.Amount,
                    BalanceAfter = source.Balance,
                    CreatedAt = now
                });

                await _ledgerEntryRepository.AddAsync(new LedgerEntry
                {
                    Id = Guid.NewGuid(),
                    TransactionId = transaction.Id,
                    AccountId = target.Id,
                    Amount = request.Amount,
                    BalanceAfter = target.Balance,
                    CreatedAt = now
                });

                await _idempotencyRecordRepository.AddAsync(new IdempotencyRecord
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    IdempotencyKey = key,
                    RequestHash = requestHash,
                    TransactionId = transaction.Id,
                    ResponseStatus = CreatedStatusCode,
                    CreatedAt = now
                });

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                _logger.LogInformation(
                    "Transfer tamamlandı. İşlem {TransactionId}. {SourceAccount} -> {TargetAccount}, tutar {Amount}.",
                    transaction.Id,
                    source.AccountNumber,
                    target.AccountNumber,
                    transaction.Amount);

                return new TransactionResponse
                {
                    TransactionId = transaction.Id,
                    SourceAccountNumber = source.AccountNumber,
                    TargetAccountNumber = target.AccountNumber,
                    Amount = transaction.Amount,
                    BalanceAfter = source.Balance,
                    Description = transaction.Description,
                    Status = transaction.Status.ToString(),
                    Direction = "Outgoing",
                    CreatedAt = transaction.CreatedAt
                };
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        private static void ValidateRequest(string idempotencyKey, string sourceNumber, string targetNumber, decimal amount)
        {
            if (string.IsNullOrEmpty(idempotencyKey) || idempotencyKey.Length > 100)
            {
                throw new BusinessException(400, "Idempotency-Key header'ı zorunludur ve en fazla 100 karakter olabilir.");
            }

            if (sourceNumber == targetNumber)
            {
                throw new BusinessException(400, "Gönderen ve alıcı hesap aynı olamaz.");
            }

            if (amount <= 0)
            {
                throw new BusinessException(400, "Transfer tutarı sıfırdan büyük olmalıdır.");
            }

            if (decimal.Round(amount, 2) != amount)
            {
                throw new BusinessException(400, "Transfer tutarı en fazla 2 ondalık basamak içerebilir.");
            }
        }

        private static string ComputeRequestHash(string sourceNumber, string targetNumber, decimal amount, string? description)
        {
            var raw = $"{sourceNumber}|{targetNumber}|{amount.ToString("F2", CultureInfo.InvariantCulture)}|{description}";
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
        }

        private async Task<TransactionResponse> BuildResponseAsync(Guid transactionId)
        {
            var transaction = await _transactionRepository.GetByIdAsync(transactionId)
                ?? throw new BusinessException(500, "İşlem kaydı bulunamadı.");

            var accountNumbers = (await _accountRepository.GetByIdsAsync(new[] { transaction.SourceAccountId, transaction.TargetAccountId }))
                .ToDictionary(a => a.Id, a => a.AccountNumber);

            var balanceAfter = (await _ledgerEntryRepository.GetByTransactionsForAccountsAsync(
                    new[] { transaction.Id }, new[] { transaction.SourceAccountId }))
                .Single().BalanceAfter;

            return new TransactionResponse
            {
                TransactionId = transaction.Id,
                SourceAccountNumber = accountNumbers[transaction.SourceAccountId],
                TargetAccountNumber = accountNumbers[transaction.TargetAccountId],
                Amount = transaction.Amount,
                BalanceAfter = balanceAfter,
                Description = transaction.Description,
                Status = transaction.Status.ToString(),
                Direction = "Outgoing",
                CreatedAt = transaction.CreatedAt
            };
        }
    }
}
