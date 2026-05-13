using DabManager.SingleRun.Modules.Transactions.Domain;

namespace DabManager.SingleRun.ViewModels;

public class DashboardViewModel
{
    public int BankCount { get; set; }
    public int AccountCount { get; set; }
    public int DabCount { get; set; }
    public int TransactionCount { get; set; }
    public decimal TotalBalance { get; set; }
    public int TotalCashLevel { get; set; }
    public IReadOnlyList<BankingTransaction> LatestTransactions { get; set; } = Array.Empty<BankingTransaction>();
}
