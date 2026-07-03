using FinancialOS.Web.Domain.Entities;
using FinancialOS.Web.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinancialOS.Web.Data;

public class FinancialOsDbContext(DbContextOptions<FinancialOsDbContext> options) : DbContext(options)
{
    public DbSet<FinanceProfile> FinanceProfiles => Set<FinanceProfile>();

    public DbSet<Debt> Debts => Set<Debt>();

    public DbSet<Investment> Investments => Set<Investment>();

    public DbSet<ExpenseItem> ExpenseItems => Set<ExpenseItem>();

    public DbSet<Goal> Goals => Set<Goal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //modelBuilder.Entity<FinanceProfile>().HasData(new FinanceProfile
        //{
        //    Id = 1,
        //    MonthlyIncome = 8500m,
        //    MonthlyExpenses = 4200m,
        //    RiskProfile = RiskProfile.Medium,
        //    IncomeStabilityIndex = 78
        //});

        //modelBuilder.Entity<Debt>().HasData(
        //    new Debt
        //    {
        //        Id = 1,
        //        Name = "Student Loan",
        //        TotalAmount = 18000m,
        //        InterestRate = 5.2m,
        //        MonthlyPayment = 400m,
        //        StartDate = new DateTime(2025, 1, 1),
        //        EndDate = null
        //    },
        //    new Debt
        //    {
        //        Id = 2,
        //        Name = "Credit Card",
        //        TotalAmount = 6200m,
        //        InterestRate = 19.9m,
        //        MonthlyPayment = 280m,
        //        StartDate = new DateTime(2026, 1, 1),
        //        EndDate = null
        //    });

        //modelBuilder.Entity<Investment>().HasData(
        //    new Investment
        //    {
        //        Id = 1,
        //        Name = "US Index Fund (VOO)",
        //        AssetType = InvestmentAssetType.Stocks,
        //        AmountInvested = 22000m,
        //        ExpectedReturn = 0.09m,
        //        RealizedProfitLoss = 1200m
        //    },
        //    new Investment
        //    {
        //        Id = 2,
        //        Name = "Gold ETF (GLD)",
        //        AssetType = InvestmentAssetType.Gold,
        //        AmountInvested = 6000m,
        //        ExpectedReturn = 0.05m,
        //        RealizedProfitLoss = 250m
        //    },
        //    new Investment
        //    {
        //        Id = 3,
        //        Name = "High-Yield Savings",
        //        AssetType = InvestmentAssetType.CashReserve,
        //        AmountInvested = 9000m,
        //        ExpectedReturn = 0.02m,
        //        RealizedProfitLoss = 0m
        //    });

        //modelBuilder.Entity<ExpenseItem>().HasData(
        //    new ExpenseItem
        //    {
        //        Id = 1,
        //        Name = "Daily Coffee Habit",
        //        Amount = 120m,
        //        ExpenseDate = new DateTime(2026, 4, 1),
        //        OpportunityCostRate = 0.08m
        //    },
        //    new ExpenseItem
        //    {
        //        Id = 2,
        //        Name = "Streaming Bundle",
        //        Amount = 45m,
        //        ExpenseDate = new DateTime(2026, 4, 1),
        //        OpportunityCostRate = 0.08m
        //    },
        //    new ExpenseItem
        //    {
        //        Id = 3,
        //        Name = "Frequent Ride-Hailing",
        //        Amount = 260m,
        //        ExpenseDate = new DateTime(2026, 4, 1),
        //        OpportunityCostRate = 0.1m
        //    });

        //modelBuilder.Entity<Goal>().HasData(
        //    new Goal
        //    {
        //        Id = 1,
        //        Name = "Emergency Fund (6 months)",
        //        Category = GoalCategory.EmergencyFund,
        //        TargetAmount = 25200m,
        //        CurrentAmount = 9000m,
        //        TargetDate = new DateTime(2027, 6, 1),
        //        IsAchieved = false,
        //        Notes = "6 months of monthly expenses ($4,200)"
        //    },
        //    new Goal
        //    {
        //        Id = 2,
        //        Name = "Pay Off Credit Card",
        //        Category = GoalCategory.Other,
        //        TargetAmount = 6200m,
        //        CurrentAmount = 0m,
        //        TargetDate = new DateTime(2027, 1, 1),
        //        IsAchieved = false,
        //        Notes = "Credit card at 19.9% — highest priority"
        //    },
        //    new Goal
        //    {
        //        Id = 3,
        //        Name = "Investment Portfolio $50k",
        //        Category = GoalCategory.Investment,
        //        TargetAmount = 50000m,
        //        CurrentAmount = 37000m,
        //        TargetDate = new DateTime(2028, 1, 1),
        //        IsAchieved = false,
        //        Notes = "Combined stocks + gold + reserves"
        //    });
    }
}
