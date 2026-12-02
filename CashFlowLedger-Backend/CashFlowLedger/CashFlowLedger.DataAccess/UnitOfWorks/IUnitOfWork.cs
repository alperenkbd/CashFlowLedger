namespace CashFlowLedger.DataAccess.UnitOfWorks
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync();
    }
}
