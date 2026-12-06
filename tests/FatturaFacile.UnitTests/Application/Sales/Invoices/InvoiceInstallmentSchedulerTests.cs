// <copyright file="InvoiceInstallmentSchedulerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceInstallmentSchedulerTests
{
    private static readonly DateOnly Day = new(2026, 1, 15);

    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Schedule_ATermWithoutInstallmentsMakesASingleOneDueAfterItsDays()
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: false);
        var invoice = Create(term.Id, gross: 122m);

        await _invoices.Installments.ScheduleAtIssueAsync(invoice, CancellationToken.None);

        var row = Assert.Single(_invoices.InvoiceInstallments.Added);
        Assert.Equal((invoice.Id, 1, Day.AddDays(30), 122m, _invoices.Sales.TenantId), (row.InvoiceId, row.Sequence, row.DueDate, row.Amount, row.TenantId));
        Assert.Equal(Day.AddDays(30), invoice.DueDate);
    }

    [Fact]
    public async Task Schedule_TheInstallmentsOfTheTermSplitTheAmountAndTheLastTakesTheRemainder()
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: false, (33.33m, 0), (33.33m, 30), (33.34m, 60));
        var invoice = Create(term.Id, gross: 100m);

        await _invoices.Installments.ScheduleAtIssueAsync(invoice, CancellationToken.None);

        var rows = _invoices.InvoiceInstallments.Added;
        Assert.Equal([1, 2, 3], rows.Select(r => r.Sequence));
        Assert.Equal([33.33m, 33.33m, 33.34m], rows.Select(r => r.Amount));
        Assert.Equal([Day, Day.AddDays(30), Day.AddDays(60)], rows.Select(r => r.DueDate));
        Assert.Equal(Day.AddDays(60), invoice.DueDate);
    }

    [Fact]
    public async Task Schedule_TheLastInstallmentAbsorbsTheRounding()
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: false, (33m, 10), (33m, 20), (34m, 30));
        var invoice = Create(term.Id, gross: 100.01m);

        await _invoices.Installments.ScheduleAtIssueAsync(invoice, CancellationToken.None);

        Assert.Equal([33m, 33m, 34.01m], _invoices.InvoiceInstallments.Added.Select(r => r.Amount));
    }

    [Fact]
    public async Task Schedule_EndOfMonthMovesTheDueDatesToTheLastDayOfTheMonth()
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: true, (50m, 30), (50m, 60));
        var invoice = Create(term.Id, gross: 100m);

        await _invoices.Installments.ScheduleAtIssueAsync(invoice, CancellationToken.None);

        Assert.Equal([new DateOnly(2026, 2, 28), new DateOnly(2026, 3, 31)], _invoices.InvoiceInstallments.Added.Select(r => r.DueDate));
        Assert.Equal(new DateOnly(2026, 3, 31), invoice.DueDate);
    }

    [Fact]
    public async Task Schedule_ASplitPaymentInvoiceSchedulesTheAmountWithoutVat()
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: false);
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", InvoiceTypes.Standard, Day, "EUR");
        invoice.SetTotals(100m, 0m, 100m, 22m, 122m);
        invoice.SetFiscalFlags("IT", splitPayment: true, reverseCharge: false);
        invoice.SetPaymentDetails(term.Id, null, null);

        await _invoices.Installments.ScheduleAtIssueAsync(invoice, CancellationToken.None);

        Assert.Equal(100m, Assert.Single(_invoices.InvoiceInstallments.Added).Amount);
    }

    [Fact]
    public async Task Schedule_TheRowsTakeTheTenantOfTheInvoice()
    {
        var term = _invoices.AddPaymentTerm(10, endOfMonth: false);
        var tenant = Guid.NewGuid();
        var invoice = Create(term.Id, gross: 100m);
        invoice.AssignTenant(tenant);

        await _invoices.Installments.ScheduleAtIssueAsync(invoice, CancellationToken.None);

        Assert.Equal(tenant, Assert.Single(_invoices.InvoiceInstallments.Added).TenantId);
    }

    [Fact]
    public async Task Schedule_AShareThatRoundsToZeroIsSkipped()
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: false, (0.01m, 10), (99.99m, 20));
        var invoice = Create(term.Id, gross: 10m);

        await _invoices.Installments.ScheduleAtIssueAsync(invoice, CancellationToken.None);

        var row = Assert.Single(_invoices.InvoiceInstallments.Added);
        Assert.Equal((2, 10m, Day.AddDays(20)), (row.Sequence, row.Amount, row.DueDate));
    }

    [Fact]
    public async Task Schedule_ALastShareWithNothingLeftIsSkipped()
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: false, (100m, 10), (50m, 20));
        var invoice = Create(term.Id, gross: 10m);

        await _invoices.Installments.ScheduleAtIssueAsync(invoice, CancellationToken.None);

        var row = Assert.Single(_invoices.InvoiceInstallments.Added);
        Assert.Equal((1, 10m, Day.AddDays(10)), (row.Sequence, row.Amount, row.DueDate));
        Assert.Equal(Day.AddDays(10), invoice.DueDate);
    }

    [Fact]
    public async Task Schedule_WithoutAPaymentTermNothingIsScheduled()
    {
        var invoice = Create(null, gross: 100m);

        await _invoices.Installments.ScheduleAtIssueAsync(invoice, CancellationToken.None);

        Assert.Empty(_invoices.InvoiceInstallments.Added);
        Assert.Null(invoice.DueDate);
    }

    [Fact]
    public async Task Schedule_AnUnknownTermOrAZeroAmountSchedulesNothing()
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: false);

        await _invoices.Installments.ScheduleAtIssueAsync(Create(Guid.NewGuid(), gross: 100m), CancellationToken.None);
        await _invoices.Installments.ScheduleAtIssueAsync(Create(term.Id, gross: 0m), CancellationToken.None);

        Assert.Empty(_invoices.InvoiceInstallments.Added);
    }

    [Theory]
    [InlineData(InvoiceTypes.CreditNote)]
    [InlineData(InvoiceTypes.Proforma)]
    public async Task Schedule_ACreditNoteOrAProformaIsSkipped(string type)
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: false);
        var invoice = Create(term.Id, gross: 100m, type);

        await _invoices.Installments.ScheduleAtIssueAsync(invoice, CancellationToken.None);

        Assert.Empty(_invoices.InvoiceInstallments.Added);
    }

    [Fact]
    public async Task Schedule_NullInvoice_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Installments.ScheduleAtIssueAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Installments.ScheduleOfAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ScheduleOf_AppliesThePaymentsInOrder()
    {
        var invoice = Create(null, gross: 100m);
        invoice.ApplyCollected(70m);
        AddRow(invoice, 2, Day.AddDays(60), 50m);
        AddRow(invoice, 1, Day.AddDays(30), 50m);

        var dto = await _invoices.Installments.ScheduleOfAsync(invoice, CancellationToken.None);

        Assert.Equal((invoice.Id, "EUR"), (dto.InvoiceId, dto.Currency));
        Assert.Equal([1, 2], dto.Installments.Select(i => i.Sequence));
        Assert.Equal([50m, 20m], dto.Installments.Select(i => i.Paid));
        Assert.Equal([0m, 30m], dto.Installments.Select(i => i.Open));
        Assert.Equal([50m, 50m], dto.Installments.Select(i => i.Amount));
        Assert.Equal([Day.AddDays(30), Day.AddDays(60)], dto.Installments.Select(i => (DateOnly)i.DueDate!));
    }

    [Fact]
    public async Task ScheduleOf_AnUnpaidInvoiceHasNothingPaid()
    {
        var invoice = Create(null, gross: 100m);
        AddRow(invoice, 1, Day, 100m);

        var dto = await _invoices.Installments.ScheduleOfAsync(invoice, CancellationToken.None);

        var row = Assert.Single(dto.Installments);
        Assert.Equal((0m, 100m), (row.Paid, row.Open));
    }

    [Fact]
    public async Task ScheduleOf_WithoutRowsFallsBackToASingleInstallmentFromTheDueDate()
    {
        var invoice = Create(null, gross: 100m);
        invoice.SetDueDate(Day.AddDays(15));
        invoice.ApplyCollected(40m);

        var dto = await _invoices.Installments.ScheduleOfAsync(invoice, CancellationToken.None);

        var row = Assert.Single(dto.Installments);
        Assert.Equal((1, (DateOnly?)Day.AddDays(15), 100m, 40m, 60m), (row.Sequence, row.DueDate, row.Amount, row.Paid, row.Open));
    }

    [Fact]
    public async Task ScheduleOf_OnlyTheInstallmentsOfTheInvoiceAreListed()
    {
        var invoice = Create(null, gross: 100m);
        var other = Create(null, gross: 100m);
        AddRow(invoice, 1, Day, 100m);
        AddRow(other, 1, Day, 100m);

        var dto = await _invoices.Installments.ScheduleOfAsync(invoice, CancellationToken.None);

        Assert.Single(dto.Installments);
    }

    private static Invoice Create(Guid? term, decimal gross, string type = InvoiceTypes.Standard)
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", type, Day, "EUR");
        invoice.SetTotals(gross, 0m, gross, 0m, gross);
        invoice.SetPaymentDetails(term, null, null);
        return invoice;
    }

    private void AddRow(Invoice invoice, int sequence, DateOnly due, decimal amount) =>
        _invoices.InvoiceInstallments.Items.Add(new InvoiceInstallment(invoice.Id, sequence, due, amount));
}
