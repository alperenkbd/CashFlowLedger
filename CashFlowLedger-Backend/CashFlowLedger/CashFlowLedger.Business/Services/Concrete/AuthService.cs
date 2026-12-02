using System.Security.Cryptography;
using CashFlowLedger.Business.DTOs.Auth;
using CashFlowLedger.Business.Services.Abstract;
using CashFlowLedger.DataAccess.Repositories.Abstract;
using CashFlowLedger.DataAccess.UnitOfWorks;
using CashFlowLedger.Entities.Concrete;
using CashFlowLedger.Entities.Enums;

namespace CashFlowLedger.Business.Services.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;

        public AuthService(
            IUserRepository userRepository,
            IAccountRepository accountRepository,
            IUnitOfWork unitOfWork,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            if (await _userRepository.ExistsByEmailAsync(email))
            {
                return null;
            }

            var now = DateTime.UtcNow;

            var user = new User
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName.Trim(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                CreatedAt = now
            };

            var account = new Account
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                AccountNumber = await GenerateAccountNumberAsync(),
                Currency = "TRY",
                Balance = 0,
                Status = AccountStatus.Active,
                CreatedAt = now
            };

            await _userRepository.AddAsync(user);
            await _accountRepository.AddAsync(account);
            await _unitOfWork.SaveChangesAsync();

            return _tokenService.CreateToken(user);
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return null;
            }

            return _tokenService.CreateToken(user);
        }

        private async Task<string> GenerateAccountNumberAsync()
        {
            string accountNumber;

            do
            {
                accountNumber = RandomNumberGenerator.GetInt32(1_000_000_000, int.MaxValue).ToString();
            }
            while (await _accountRepository.ExistsByAccountNumberAsync(accountNumber));

            return accountNumber;
        }
    }
}
