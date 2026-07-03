using Microsoft.EntityFrameworkCore;

namespace FinancialOS.Web.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FinancialOsDbContext>();
        await db.Database.EnsureCreatedAsync();
        await ApplyMigrations(db);
    }

    private static async Task ApplyMigrations(FinancialOsDbContext db)
    {
        // Add Investment.Name if missing
        try { await db.Database.ExecuteSqlRawAsync("ALTER TABLE Investments ADD COLUMN Name TEXT NOT NULL DEFAULT ''"); }
        catch { /* already exists */ }

        // Add Debt.PaymentFrequencyDays if missing (v3: custom payment frequency support)
        try { await db.Database.ExecuteSqlRawAsync("ALTER TABLE Debts ADD COLUMN PaymentFrequencyDays INTEGER NOT NULL DEFAULT 30"); }
        catch { /* already exists */ }

        // Create Goals table if not present (v2)
        await db.Database.ExecuteSqlRawAsync(@"
            CREATE TABLE IF NOT EXISTS Goals (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL DEFAULT '',
                Category INTEGER NOT NULL DEFAULT 9,
                TargetAmount REAL NOT NULL DEFAULT 0,
                CurrentAmount REAL NOT NULL DEFAULT 0,
                TargetDate TEXT,
                IsAchieved INTEGER NOT NULL DEFAULT 0,
                Notes TEXT
            )
        ");
    }
}
