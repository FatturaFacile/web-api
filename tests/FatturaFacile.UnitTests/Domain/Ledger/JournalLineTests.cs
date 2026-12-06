// <copyright file="JournalLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class JournalLineTests
{
    private static readonly DateOnly Day = new(2026, 3, 31);

    [Fact]
    public void NewLine_KeepsTheTransactionAndTheFunctionalAmounts()
    {
        var entry = Guid.NewGuid();
        var account = Guid.NewGuid();

        var line = new JournalLine(entry, Day, 1, account, "Sale", 100m, 0m, "USD", 0.9m, 90m, 0m);

        Assert.Equal((entry, Day, 1, account, "Sale", 100m, 0m, "USD", 0.9m), (line.JournalEntryId, line.PostingDate, line.LineNumber, line.AccountId, line.Description, line.DebitAmount, line.CreditAmount, line.Currency, line.ExchangeRate));
        Assert.Equal((90m, 0m, 90m), (line.FunctionalDebit, line.FunctionalCredit, line.AmountInFunctionalCurrency));
    }

    [Fact]
    public void LedgerAmounts_FallBackToTheTransactionAmountsWithoutFunctionalOnes()
    {
        var line = new JournalLine(Guid.NewGuid(), Day, 1, Guid.NewGuid(), "Sale", 0m, 40m, "EUR", 1m, functionalDebit: null, functionalCredit: null);

        Assert.Equal((0m, 40m), (line.LedgerDebit(), line.LedgerCredit()));
    }

    [Fact]
    public void AssignTenant_StampsTheOwner()
    {
        var line = Line();
        var tenant = Guid.NewGuid();

        line.AssignTenant(tenant);

        Assert.Equal(tenant, line.TenantId);
    }

    [Fact]
    public void Dimension_Partner_Vat_Clear_AndCompete_StoreTheirFields()
    {
        var line = Line();
        var cost = Guid.NewGuid();
        var profit = Guid.NewGuid();
        var project = Guid.NewGuid();
        var partner = Guid.NewGuid();
        var vat = Guid.NewGuid();

        line.Dimension(cost, profit, project);
        line.Partner("customer", partner);
        line.Vat(vat, 100m, 22m, 22m, "standard");
        line.Clear(isCleared: true, "REF-1");
        line.Compete(Day, Day.AddDays(30));

        Assert.Equal((cost, profit, project), (line.CostCenterId, line.ProfitCenterId, line.ProjectId));
        Assert.Equal(("customer", partner), (line.PartnerType, line.PartnerId));
        Assert.Equal((vat, 100m, 22m, 22m, "standard"), (line.VatCodeId, line.VatBaseAmount, line.VatTaxAmount, line.VatRatePercent, line.VatTreatment));
        Assert.Equal((true, "REF-1"), (line.IsCleared, line.ClearingReference));
        Assert.Equal((Day, Day.AddDays(30)), (line.CompetenceStartDate, line.CompetenceEndDate));
    }

    private static JournalLine Line() =>
        new(Guid.NewGuid(), Day, 1, Guid.NewGuid(), "Sale", 10m, 0m, "EUR", 1m, 10m, 0m);
}
