// <copyright file="RecurringContractDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.UnitTests.Domain.RecurringContracts;

/// <summary>
/// The recurring contract entities and their value lists.
/// </summary>
public sealed class RecurringContractDomainTests
{
    [Fact]
    public void NewContract_StartsAsADraftBilledFromItsStartDate()
    {
        var contract = NewContract();

        Assert.Equal(RecurringContractStatuses.Draft, contract.Status);
        Assert.Equal(new DateOnly(2026, 1, 1), contract.NextBillingDate);
        Assert.Equal(BillingFrequencies.Monthly, contract.BillingFrequency);
        Assert.Equal(BillingTimings.InAdvance, contract.BillingTiming);
        Assert.Equal(RecurringContract.DefaultNoticePeriodDays, contract.NoticePeriodDays);
        Assert.False(contract.AutoRenew);
        Assert.Null(contract.CancelledAt);
    }

    [Fact]
    public void Setters_ReplaceTheirGroupOfFields()
    {
        var contract = NewContract();
        var customer = Guid.NewGuid();
        var term = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        contract.AssignCustomer(customer);
        contract.Describe("CTR-2", "Licence", RecurringContractTypes.SoftwareLicense, "notes");
        contract.SetStatus(RecurringContractStatuses.Active);
        contract.SetTerm(new DateOnly(2026, 2, 1), new DateOnly(2027, 1, 31));
        contract.SetBilling(BillingFrequencies.CustomDays, 14, BillingTimings.InArrears, new DateOnly(2026, 3, 1));
        contract.SetRenewal(autoRenew: true, 12, 60);
        contract.SetCurrency("EUR");
        contract.SetPayment(term, "bank transfer", autoIssue: true);
        contract.AssignTenant(tenant);

        Assert.Equal(customer, contract.CustomerId);
        Assert.Equal("CTR-2", contract.ContractNumber);
        Assert.Equal("Licence", contract.Title);
        Assert.Equal("notes", contract.Notes);
        Assert.Equal(RecurringContractStatuses.Active, contract.Status);
        Assert.Equal(new DateOnly(2027, 1, 31), contract.EndDate);
        Assert.Equal(14, contract.CustomIntervalDays);
        Assert.Equal(new DateOnly(2026, 3, 1), contract.NextBillingDate);
        Assert.True(contract.AutoRenew);
        Assert.Equal(60, contract.NoticePeriodDays);
        Assert.Equal("EUR", contract.Currency);
        Assert.Equal(term, contract.PaymentTermId);
        Assert.True(contract.InvoiceAutoIssue);
        Assert.Equal(tenant, contract.TenantId);
    }

    [Fact]
    public void Contract_RefusesBlankAndTooLongTexts()
    {
        var contract = NewContract();

        Assert.ThrowsAny<ArgumentException>(() => contract.Describe(" ", "Title", "maintenance", null));
        Assert.ThrowsAny<ArgumentException>(() => contract.SetPayment(null, new string('x', 65), autoIssue: false));
        Assert.ThrowsAny<ArgumentException>(() => contract.SetStatus(string.Empty));
    }

    [Fact]
    public void Line_ConfiguresItsOptionalParts()
    {
        var line = new RecurringContractLine(Guid.NewGuid(), "Support", 2m, 10m);
        var product = Guid.NewGuid();
        var vat = Guid.NewGuid();

        line.Configure(product, 3, 5m, vat, 7.7m, ProrationModes.DailyExact);
        line.AssignTenant(Guid.NewGuid());

        Assert.Equal(product, line.ProductId);
        Assert.Equal(3, line.SortOrder);
        Assert.Equal(5m, line.DiscountPercent);
        Assert.Equal(vat, line.VatRateId);
        Assert.Equal(7.7m, line.TaxRate);
        Assert.Equal(ProrationModes.DailyExact, line.ProrationMode);
        Assert.NotNull(line.TenantId);
    }

    [Fact]
    public void Clause_StartsWithTheDefaultsAndIsRevised()
    {
        var clause = new ContractIndexationClause(Guid.NewGuid(), PriceIndexTypes.IstatFoi, 100m, "2026-01", new DateOnly(2027, 1, 1));

        Assert.Equal(12, clause.AdjustmentFrequencyMonths);
        Assert.Equal(100m, clause.PassThroughPercent);
        Assert.True(clause.IsActive);

        clause.Revise(PriceIndexTypes.SwissIpc, 101.5m, "2026-02", new DateOnly(2027, 2, 1));
        clause.SetAdjustment(6, 75m, -1m, 5m);
        clause.AssignTenant(Guid.NewGuid());

        Assert.Equal(PriceIndexTypes.SwissIpc, clause.IndexType);
        Assert.Equal(101.5m, clause.BaseIndexValue);
        Assert.Equal("2026-02", clause.BaseIndexPeriod);
        Assert.Equal(new DateOnly(2027, 2, 1), clause.NextAdjustmentDate);
        Assert.Equal(6, clause.AdjustmentFrequencyMonths);
        Assert.Equal(75m, clause.PassThroughPercent);
        Assert.Equal(-1m, clause.FloorPercent);
        Assert.Equal(5m, clause.CapPercent);
    }

    [Fact]
    public void Log_KeepsTheFiguresItWasCreatedWith()
    {
        var contract = Guid.NewGuid();
        var clause = Guid.NewGuid();
        var user = Guid.NewGuid();
        var at = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);

        var log = new ContractIndexationLog(contract, clause)
        {
            PeriodFrom = "2025-01",
            PeriodTo = "2026-01",
            OldIndexValue = 100m,
            NewIndexValue = 102m,
            RawDeltaPercent = 2m,
            AppliedDeltaPercent = 2m,
            OldRecurringTotal = 50m,
            NewRecurringTotal = 51m,
            AppliedAt = at,
            AppliedByUserId = user,
        };
        log.AssignTenant(Guid.NewGuid());

        Assert.Equal(contract, log.RecurringContractId);
        Assert.Equal(clause, log.ClauseId);
        Assert.Equal(102m, log.NewIndexValue);
        Assert.Equal(at, log.AppliedAt);
        Assert.NotNull(log.TenantId);
    }

    [Fact]
    public void Rate_IsRevisedInPlace()
    {
        var rate = new PriceIndexRate(PriceIndexTypes.IstatFoi, "2026-01", 100m);

        rate.Revise(101m, new DateOnly(2026, 2, 15), "ISTAT bulletin");
        rate.AssignTenant(Guid.NewGuid());

        Assert.Equal(101m, rate.IndexValue);
        Assert.Equal(new DateOnly(2026, 2, 15), rate.PublishedAt);
        Assert.Equal("ISTAT bulletin", rate.SourceReference);
        Assert.ThrowsAny<ArgumentException>(() => rate.Revise(1m, null, new string('s', 256)));
    }

    [Fact]
    public void ValueLists_ListEveryAcceptedValue()
    {
        Assert.Equal(4, RecurringContractTypes.All.Count);
        Assert.Equal(5, RecurringContractStatuses.All.Count);
        Assert.Equal(5, BillingFrequencies.All.Count);
        Assert.Equal(2, BillingTimings.All.Count);
        Assert.Equal(3, ProrationModes.All.Count);
        Assert.Equal(3, PriceIndexTypes.All.Count);
        Assert.DoesNotContain(PriceIndexTypes.None, PriceIndexTypes.Published);
    }

    private static RecurringContract NewContract() =>
        new(Guid.NewGuid(), "CTR-1", "Maintenance", RecurringContractTypes.Maintenance, new DateOnly(2026, 1, 1), "CHF");
}
