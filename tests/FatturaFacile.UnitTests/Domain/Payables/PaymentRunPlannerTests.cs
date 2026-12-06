// <copyright file="PaymentRunPlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class PaymentRunPlannerTests
{
    private static readonly DateOnly Cutoff = new(2026, 6, 30);
    private static readonly IReadOnlyDictionary<Guid, SkontoTerms?> NoTerms = new Dictionary<Guid, SkontoTerms?>();

    [Fact]
    public void Plan_SelectsTheDueInvoicesAndGroupsThemByTransfer()
    {
        var supplier = Guid.NewGuid();
        var a = Item(supplier, "A", 100m, "2026-06-10");
        var b = Item(supplier, "B", 50.5m, "2026-06-20");
        var later = Item(supplier, "C", 70m, "2026-08-01");

        var plan = PaymentRunPlanner.Plan([b, a, later], [], NoTerms, Criteria(), []);

        Assert.Equal(["A", "B"], plan.Items.Select(i => i.DocumentNumber));
        var transfer = Assert.Single(plan.Transfers);
        Assert.Equal((150.5m, 150.5m, "CH93", 2), (transfer.GrossAmount, transfer.Amount, transfer.CreditorIban, transfer.ItemIds.Count));
        Assert.Equal((150.5m, 0m, 0m, 150.5m, 2, 1), (plan.Totals.DebitTotal, plan.Totals.CreditNettedTotal, plan.Totals.SkontoTotal, plan.Totals.NetTotal, plan.Totals.ItemsCount, plan.Totals.TransfersCount));
        Assert.All(plan.Items, i => Assert.Equal(PayableSelectionReasons.Due, i.SelectionReason));
        Assert.Empty(plan.Excluded);
    }

    [Fact]
    public void Plan_SeparatesTransfersBySupplierAndIban()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var rows = new[]
        {
            Item(first, "A", 10m, "2026-06-01", iban: "ch93"),
            Item(first, "B", 10m, "2026-06-02", iban: "DE89"),
            Item(second, "C", 10m, "2026-06-03", iban: "CH93"),
        };

        var plan = PaymentRunPlanner.Plan(rows, [], NoTerms, Criteria(), []);

        Assert.Equal(3, plan.Transfers.Count);
        Assert.Contains(plan.Transfers, t => string.Equals(t.CreditorIban, "CH93", StringComparison.Ordinal) && t.SupplierId == first);
    }

    [Fact]
    public void Plan_TakesTheDiscountAndPicksInvoicesWhoseDeadlineFallsInside()
    {
        var supplier = Guid.NewGuid();
        var notDue = Item(supplier, "A", 1000m, "2026-09-01");
        var terms = new Dictionary<Guid, SkontoTerms?> { [notDue.Id] = new SkontoTerms(2m, 60, 90, SkontoSources.SupplierAgreement) };

        var withDiscount = PaymentRunPlanner.Plan([notDue], [], terms, Criteria(), []);
        var withoutDiscount = PaymentRunPlanner.Plan([notDue], [], terms, Criteria(skonto: false), []);

        var row = Assert.Single(withDiscount.Items);
        Assert.Equal(PayableSelectionReasons.Skonto, row.SelectionReason);
        Assert.Equal((2m, 20m, 980m), (row.SkontoPercentage, row.SkontoAmount, row.CashAmount));
        Assert.Equal(new DateOnly(2026, 6, 30), row.SkontoDeadline);
        Assert.Equal(20m, withDiscount.Totals.SkontoTotal);
        Assert.Empty(withoutDiscount.Items);
    }

    [Fact]
    public void Plan_WithSelectAll_TakesInvoicesThatAreNotDue()
    {
        var item = Item(Guid.NewGuid(), "A", 10m, "2027-01-01");

        var plan = PaymentRunPlanner.Plan([item], [], NoTerms, Criteria(selectAll: true), []);

        Assert.Single(plan.Items);
    }

    [Fact]
    public void Plan_LeavesOutInvoicesWithoutAnIban()
    {
        var supplier = Guid.NewGuid();
        var noIban = Item(supplier, "A", 10m, "2026-06-01", iban: null);
        var empty = Item(supplier, "B", 10m, "2026-06-01", iban: string.Empty);
        var kept = new PlannedExclusion(Guid.NewGuid(), "H-1", supplier, "held");

        var plan = PaymentRunPlanner.Plan([noIban, empty], [], NoTerms, Criteria(), [kept]);

        Assert.Empty(plan.Items);
        Assert.Equal(["held", "missing_iban", "missing_iban"], plan.Excluded.Select(e => e.Reason));
    }

    [Fact]
    public void Plan_OffsetsCreditNotesOldestDueFirst()
    {
        var supplier = Guid.NewGuid();
        var invoice = Item(supplier, "A", 100m, "2026-06-01");
        var second = Item(supplier, "B", 50m, "2026-06-05");
        var oldCredit = Item(supplier, "CN-1", 30m, "2026-05-01", PayableKinds.CreditNote);
        var newCredit = Item(supplier, "CN-2", 200m, "2026-05-10", PayableKinds.CreditNote);
        var unused = Item(supplier, "CN-3", 10m, "2026-05-20", PayableKinds.CreditNote);

        var plan = PaymentRunPlanner.Plan([second, invoice], [newCredit, unused, oldCredit], NoTerms, Criteria(), []);

        Assert.Equal((150m, 150m, 0m), (plan.Totals.DebitTotal, plan.Totals.CreditNettedTotal, plan.Totals.NetTotal));
        Assert.Equal(3, plan.Offsets.Count);
        Assert.Equal((invoice.Id, oldCredit.Id, 30m), (plan.Offsets[0].DebitItemId, plan.Offsets[0].CreditItemId, plan.Offsets[0].Amount));
        Assert.Equal(2, plan.Items.Count(i => string.Equals(i.Kind, PayableKinds.CreditNote, StringComparison.Ordinal)));
        var credit = plan.Items.Single(i => string.Equals(i.DocumentNumber, "CN-2", StringComparison.Ordinal));
        Assert.Equal(120m, credit.CreditUsedAmount);
        Assert.DoesNotContain(plan.Items, i => string.Equals(i.DocumentNumber, "CN-3", StringComparison.Ordinal));
    }

    [Fact]
    public void Plan_DoesNotMixLinkedAndManualCreditNotes()
    {
        var supplier = Guid.NewGuid();
        var invoice = Item(supplier, "A", 100m, "2026-06-01");
        var manualCredit = Item(supplier, "CN-M", 40m, "2026-05-01", PayableKinds.CreditNote, linked: false);

        var plan = PaymentRunPlanner.Plan([invoice], [manualCredit], NoTerms, Criteria(), []);

        Assert.Empty(plan.Offsets);
        Assert.Equal(100m, plan.Totals.NetTotal);
    }

    [Fact]
    public void Plan_WithoutNetting_IgnoresTheCreditNotes()
    {
        var supplier = Guid.NewGuid();
        var invoice = Item(supplier, "A", 100m, "2026-06-01");
        var credit = Item(supplier, "CN", 40m, "2026-05-01", PayableKinds.CreditNote);

        var plan = PaymentRunPlanner.Plan([invoice], [credit], NoTerms, Criteria(net: false), []);

        Assert.Empty(plan.Offsets);
        Assert.Single(plan.Items);
    }

    [Fact]
    public void Plan_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => PaymentRunPlanner.Plan(null!, [], NoTerms, Criteria(), []));
        Assert.Throws<ArgumentNullException>(() => PaymentRunPlanner.Plan([], null!, NoTerms, Criteria(), []));
        Assert.Throws<ArgumentNullException>(() => PaymentRunPlanner.Plan([], [], null!, Criteria(), []));
        Assert.Throws<ArgumentNullException>(() => PaymentRunPlanner.Plan([], [], NoTerms, null!, []));
        Assert.Throws<ArgumentNullException>(() => PaymentRunPlanner.Plan([], [], NoTerms, Criteria(), null!));
    }

    private static PlanCriteria Criteria(bool skonto = true, bool net = true, bool selectAll = false, DateOnly? execution = null) =>
        new(Cutoff, execution ?? new DateOnly(2026, 6, 1), skonto, net, "EUR", selectAll);

    private static PayableOpenItem Item(Guid supplier, string number, decimal open, string due, string kind = PayableKinds.Invoice, string? iban = "CH93", bool linked = true)
    {
        var item = new PayableOpenItem(supplier, linked ? Guid.NewGuid() : null);
        item.Describe(supplier, PayableSources.ElectronicXml, kind, number, new DateOnly(2026, 5, 1), DateOnly.Parse(due, System.Globalization.CultureInfo.InvariantCulture), "EUR");
        item.ApplyLedger(open, 0m, 0m, open, PayableItemStatuses.Open);
        item.SetCreditorIban(iban);
        return item;
    }
}
