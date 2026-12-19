// <copyright file="ExpenseTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable S107, S4457

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Travel;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the expense management HTTP tests: rows are written straight to the database.</summary>
public static class ExpenseTestSupport
{
    /// <summary>The route of the module.</summary>
    public const string Root = "/api/v1/expense-management";

    /// <summary>Sets the country and the currency of the company, which choose the fiscal jurisdiction.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="country">The country.</param>
    /// <param name="currency">The base currency.</param>
    /// <returns>A task.</returns>
    public static Task SetCountryAsync(this ApiFactory factory, Guid tenantId, string country, string currency)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var tenant = await db.Set<Tenant>().IgnoreQueryFilters().FirstAsync(t => t.Id == tenantId);
            db.Entry(tenant).Property(t => t.Country).CurrentValue = country;
            db.Entry(tenant).Property(t => t.DefaultCurrency).CurrentValue = currency;
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Finds a shared category.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="code">The code of the category.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> CategoryIdAsync(this ApiFactory factory, string code)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
            (await db.Set<ExpenseCategory>().IgnoreQueryFilters().FirstAsync(c => c.TenantId == null && c.Code == code)).Id);
    }

    /// <summary>Adds a corporate card.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="holder">The card holder.</param>
    /// <param name="last4">The last four digits.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="active">True when the card is in use.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedCardAsync(this ApiFactory factory, Guid tenantId, string holder = "Ada Lovelace", string last4 = "4242", string currency = "EUR", bool active = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var card = new ExpenseCardAccount { HolderName = holder, CardLast4 = last4, Currency = currency, IsActive = active, Issuer = "Bank" };
            card.AssignTenant(tenantId);
            _ = db.Set<ExpenseCardAccount>().Add(card);
            _ = await db.SaveChangesAsync();
            return card.Id;
        });
    }

    /// <summary>Adds a card statement line.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="cardId">The card.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="status">The reconciliation status.</param>
    /// <param name="day">The day of the purchase.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedTransactionAsync(this ApiFactory factory, Guid tenantId, Guid cardId, decimal amount = 50m, string currency = "EUR", string status = "unmatched", string day = "2028-03-10")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = new ExpenseCardTransaction
            {
                CardAccountId = cardId,
                MerchantName = "Trattoria",
                TransactionDate = DateOnly.Parse(day, System.Globalization.CultureInfo.InvariantCulture),
                Amount = amount,
                Currency = currency,
                Status = status,
            };
            row.AssignTenant(tenantId);
            _ = db.Set<ExpenseCardTransaction>().Add(row);
            _ = await db.SaveChangesAsync();
            return row.Id;
        });
    }

    /// <summary>Adds an expense report.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="userId">The employee.</param>
    /// <param name="status">The status.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="number">The number.</param>
    /// <param name="total">The total.</param>
    /// <param name="approved">The approved amount.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="reimbursable">The reimbursable amount.</param>
    /// <param name="taxable">The taxable amount.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedReportAsync(
        this ApiFactory factory,
        Guid tenantId,
        Guid userId,
        string status = "draft",
        string currency = "EUR",
        string number = "ER-2028-0001",
        decimal total = 0m,
        decimal approved = 0m,
        DateOnly? periodStart = null,
        decimal reimbursable = 0m,
        decimal taxable = 0m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var start = periodStart ?? new DateOnly(2028, 3, 1);
            var report = new ExpenseReport
            {
                ReportNumber = number,
                UserId = userId,
                Status = status,
                Currency = currency,
                TotalAmount = total,
                ApprovedAmount = approved,
                ReimbursableAmount = reimbursable,
                TaxableAmount = taxable,
                PeriodStart = start,
                PeriodEnd = start.AddDays(30),
                Jurisdiction = "IT",
            };
            report.AssignTenant(tenantId);
            _ = db.Set<ExpenseReport>().Add(report);
            _ = await db.SaveChangesAsync();
            return report.Id;
        });
    }

    /// <summary>Adds an expense line to a report.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="reportId">The report.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="category">The code of the category.</param>
    /// <param name="day">The day of the expense.</param>
    /// <param name="violationsJson">The stored violations.</param>
    /// <param name="merchant">The merchant.</param>
    /// <returns>The identifier.</returns>
    public static async Task<Guid> SeedLineAsync(
        this ApiFactory factory,
        Guid tenantId,
        Guid reportId,
        decimal amount = 50m,
        string category = "meals",
        string day = "2028-03-10",
        string? violationsJson = null,
        string merchant = "Trattoria da Mario")
    {
        ArgumentNullException.ThrowIfNull(factory);
        var categoryId = await factory.CategoryIdAsync(category);
        return await factory.InGlobalScopeAsync(async db =>
        {
            var line = new ExpenseLine
            {
                ExpenseReportId = reportId,
                ExpenseDate = DateOnly.Parse(day, System.Globalization.CultureInfo.InvariantCulture),
                CategoryId = categoryId,
                MerchantName = merchant,
                NormalizedMerchant = FatturaFacile.Application.ExpenseManagement.ExpenseDuplicateDetector.NormalizeMerchant(merchant),
                OriginalAmount = amount,
                OriginalCurrency = "EUR",
                AmountInBaseCurrency = amount,
                PolicyViolationsJson = violationsJson,
            };
            line.AssignTenant(tenantId);
            _ = db.Set<ExpenseLine>().Add(line);
            _ = await db.SaveChangesAsync();
            return line.Id;
        });
    }

    /// <summary>Adds a per-diem allowance to a report.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="reportId">The report.</param>
    /// <param name="taxable">The taxable excess.</param>
    /// <returns>A task.</returns>
    public static Task SeedPerDiemAsync(this ApiFactory factory, Guid tenantId, Guid reportId, decimal taxable)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = new ExpensePerDiem { ExpenseReportId = reportId, CountryCode = "IT", TaxableExcessAmount = taxable, GrossAllowanceAmount = taxable };
            row.AssignTenant(tenantId);
            _ = db.Set<ExpensePerDiem>().Add(row);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds a business trip with a paid advance.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="userId">The employee.</param>
    /// <param name="advance">The advance.</param>
    /// <param name="reconciled">True when the trip is settled.</param>
    /// <returns>A task.</returns>
    public static Task SeedAdvanceAsync(this ApiFactory factory, Guid tenantId, Guid userId, decimal advance, bool reconciled = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var trip = new TravelTrip
            {
                Number = "TR-2028-0001",
                UserId = userId,
                Purpose = "Fair",
                DestinationCity = "Milan",
                DestinationCountry = "IT",
                StartDate = new DateOnly(2028, 3, 1),
                EndDate = new DateOnly(2028, 3, 2),
                AdvanceAmount = advance,
                AdvancePaidAt = new DateOnly(2028, 2, 20),
                ReconciledAt = reconciled ? DateTime.UtcNow : null,
            };
            trip.AssignTenant(tenantId);
            _ = db.Set<TravelTrip>().Add(trip);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Reads a line straight from the database.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The line identifier.</param>
    /// <returns>The line.</returns>
    public static Task<ExpenseLine> LineAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db => await db.Set<ExpenseLine>().IgnoreQueryFilters().AsNoTracking().FirstAsync(l => l.Id == id));
    }

    /// <summary>Reads a report straight from the database.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The report identifier.</param>
    /// <returns>The report.</returns>
    public static Task<ExpenseReport> ReportAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db => await db.Set<ExpenseReport>().IgnoreQueryFilters().AsNoTracking().FirstAsync(r => r.Id == id));
    }

    /// <summary>Counts the history entries of a report.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="reportId">The report.</param>
    /// <param name="action">The action.</param>
    /// <returns>The count.</returns>
    public static Task<int> AuditCountAsync(this ApiFactory factory, Guid reportId, string action)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
            await db.Set<ExpenseAuditLog>().IgnoreQueryFilters().CountAsync(a => a.ExpenseReportId == reportId && a.Action == action));
    }

    /// <summary>Counts the statement lines of a card.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="cardId">The card.</param>
    /// <returns>The count.</returns>
    public static Task<int> TransactionCountAsync(this ApiFactory factory, Guid cardId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
            await db.Set<ExpenseCardTransaction>().IgnoreQueryFilters().CountAsync(t => t.CardAccountId == cardId));
    }

    /// <summary>Counts the payouts of a report.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="reportId">The report.</param>
    /// <returns>The count.</returns>
    public static Task<int> PayoutCountAsync(this ApiFactory factory, Guid reportId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
            await db.Set<ExpensePayout>().IgnoreQueryFilters().CountAsync(p => p.ExpenseReportId == reportId));
    }

    /// <summary>Counts the lines of a report that were not deleted.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="reportId">The report.</param>
    /// <returns>The count.</returns>
    public static Task<int> LiveLineCountAsync(this ApiFactory factory, Guid reportId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
            await db.Set<ExpenseLine>().IgnoreQueryFilters().CountAsync(l => l.ExpenseReportId == reportId && l.DeletedAt == null));
    }

    /// <summary>Sets the status and the amounts of a report straight in the database.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="reportId">The report.</param>
    /// <param name="status">The status.</param>
    /// <returns>A task.</returns>
    public static Task SetStatusAsync(this ApiFactory factory, Guid reportId, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var report = await db.Set<ExpenseReport>().IgnoreQueryFilters().FirstAsync(r => r.Id == reportId);
            report.Status = status;
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Stores a receipt row (without a file).</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="sha256">The hash of the file.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedReceiptAsync(this ApiFactory factory, Guid tenantId, string sha256 = "abc123")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var receipt = new ExpenseReceipt { Sha256 = sha256, Path = "none/receipt.txt", OriginalName = "receipt.txt", MimeType = "text/plain", SizeBytes = 3, DocumentId = Guid.NewGuid() };
            receipt.AssignTenant(tenantId);
            _ = db.Set<ExpenseReceipt>().Add(receipt);
            _ = await db.SaveChangesAsync();
            return receipt.Id;
        });
    }

    /// <summary>Reads a card transaction.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The transaction.</param>
    /// <returns>The stored card transaction.</returns>
    public static Task<ExpenseCardTransaction> TransactionAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db => await db.Set<ExpenseCardTransaction>().IgnoreQueryFilters().AsNoTracking().FirstAsync(t => t.Id == id));
    }

    /// <summary>Counts the mileage claims of a report that were not deleted.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="reportId">The report.</param>
    /// <returns>The count.</returns>
    public static Task<int> MileageCountAsync(this ApiFactory factory, Guid reportId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
            await db.Set<ExpenseMileageClaim>().IgnoreQueryFilters().CountAsync(m => m.ExpenseReportId == reportId && m.DeletedAt == null));
    }

    /// <summary>Counts the allowances of a report that were not deleted.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="reportId">The report.</param>
    /// <returns>The count.</returns>
    public static Task<int> PerDiemCountAsync(this ApiFactory factory, Guid reportId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
            await db.Set<ExpensePerDiem>().IgnoreQueryFilters().CountAsync(p => p.ExpenseReportId == reportId && p.DeletedAt == null));
    }

    /// <summary>Stores a payout without a file.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="reportId">The report.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedPayoutWithoutFileAsync(this ApiFactory factory, Guid tenantId, Guid reportId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var payout = new ExpensePayout { ExpenseReportId = reportId, Channel = "payroll", TotalAmount = 10m, FileName = "x.json" };
            payout.AssignTenant(tenantId);
            _ = db.Set<ExpensePayout>().Add(payout);
            _ = await db.SaveChangesAsync();
            return payout.Id;
        });
    }
}
