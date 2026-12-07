// <copyright file="WithholdingSettlementCalculationServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class WithholdingSettlementCalculationServiceTests
{
    private static readonly DateOnly TenthOfMarch = new(2026, 3, 10);
    private readonly WithholdingHarness _harness = new();
    private readonly Guid _supplier = Guid.NewGuid();

    [Fact]
    public async Task CalculateAsync_AFullPaymentWithholdsTheWholeTax()
    {
        _ = _harness.AddPayment(_harness.AddInvoice(_supplier), 1020m, TenthOfMarch);

        var calculated = await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None);

        var line = Assert.Single(calculated.Lines);
        Assert.Equal((200m, 200m, "EUR", new DateOnly(2026, 4, 16), _harness.Ledger.UserId), (calculated.Settlement.TotalWithheld, calculated.Settlement.TotalF24, calculated.Settlement.Currency, calculated.Settlement.DueDate, calculated.Settlement.CalculatedBy));
        Assert.Equal((1220m, 1000m, 20m, 200m, "1040", "A", false, "FT-1", _supplier, TenthOfMarch), (line.GrossPaid, line.TaxableAmount, line.RatePercent, line.WithheldAmount, line.F24Code, line.Reason, line.DetailAssumed, line.InvoiceNumber, line.SupplierId, line.PaidAt));
        Assert.Same(calculated.Settlement, Assert.Single(_harness.Settlements.Items));
        Assert.Single(_harness.Lines.Items);
    }

    [Fact]
    public async Task CalculateAsync_APartialPaymentWithholdsTheMatchingPartOfTheTax()
    {
        _ = _harness.AddPayment(_harness.AddInvoice(_supplier), 510m, TenthOfMarch);

        var line = Assert.Single((await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None)).Lines);

        Assert.Equal((610m, 500m, 100m), (line.GrossPaid, line.TaxableAmount, line.WithheldAmount));
    }

    [Fact]
    public async Task CalculateAsync_AnOverpaymentNeverWithholdsMoreThanTheTax()
    {
        _ = _harness.AddPayment(_harness.AddInvoice(_supplier), 2000m, TenthOfMarch);

        var line = Assert.Single((await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None)).Lines);

        Assert.Equal(200m, line.WithheldAmount);
    }

    [Fact]
    public async Task CalculateAsync_ATaxableAmountThatIsNotStatedIsAssumedFromTheRate()
    {
        _ = _harness.AddPayment(_harness.AddInvoice(_supplier, taxable: null), 1020m, TenthOfMarch);

        var line = Assert.Single((await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None)).Lines);

        Assert.Equal((1000m, true), (line.TaxableAmount, line.DetailAssumed));
    }

    [Fact]
    public async Task CalculateAsync_AnAssumedTaxableAmountWithoutARateIsTheGrossAmount()
    {
        _ = _harness.AddPayment(_harness.AddInvoice(_supplier, taxable: null, rate: 0m), 1020m, TenthOfMarch);

        var line = Assert.Single((await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None)).Lines);

        Assert.Equal((1220m, true), (line.TaxableAmount, line.DetailAssumed));
    }

    [Fact]
    public async Task CalculateAsync_AContributionWithholdingIsNotPaidWithTheF24Form()
    {
        _ = _harness.AddPayment(_harness.AddInvoice(_supplier, type: "RT04"), 1020m, TenthOfMarch);

        var calculated = await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None);

        Assert.Equal((null, 200m, 0m), (Assert.Single(calculated.Lines).F24Code, calculated.Settlement.TotalWithheld, calculated.Settlement.TotalF24));
    }

    [Fact]
    public async Task CalculateAsync_LeavesOutWhatIsNotAPaymentOfTheMonthOnAnInvoiceThatWithholds()
    {
        var invoice = _harness.AddInvoice(_supplier);
        _ = _harness.AddPayment(invoice, 100m, new DateOnly(2026, 2, 28));
        _ = _harness.AddPayment(invoice, 100m, new DateOnly(2026, 4, 1));
        _ = _harness.AddPayment(invoice, 100m, TenthOfMarch, SupplierPayment.BankFeeType);
        var plain = new PassiveInvoice(_supplier, "FT-2", new DateOnly(2026, 2, 1));
        plain.SetAmounts(122m, 100m, 22m, 0m, 0m, 0m);
        _harness.Invoices.Items.Add(plain);
        _ = _harness.AddPayment(plain, 122m, TenthOfMarch);
        _harness.Payments.Items.Add(new SupplierPayment(Guid.NewGuid(), 10m, TenthOfMarch, SupplierPayment.PaymentType));

        var calculated = await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None);

        Assert.Empty(calculated.Lines);
        Assert.Equal((0m, 0m), (calculated.Settlement.TotalWithheld, calculated.Settlement.TotalF24));
    }

    [Fact]
    public async Task CalculateAsync_LeavesOutCreditNotesAndInvoicesWithNothingDue()
    {
        var credit = _harness.AddInvoice(_supplier, number: "NC-1");
        credit.SetKind(PassiveInvoiceStatuses.CreditNoteDocumentType, "EUR");
        var settled = _harness.AddInvoice(_supplier, number: "FT-3");
        settled.SetAmounts(200m, 200m, 0m, 0m, 0m, 200m);
        _ = _harness.AddPayment(credit, 1020m, TenthOfMarch);
        _ = _harness.AddPayment(settled, 10m, TenthOfMarch);

        var calculated = await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None);

        Assert.Empty(calculated.Lines);
    }

    [Fact]
    public async Task CalculateAsync_AddsALinePerWithholdingOfTheInvoice()
    {
        var invoice = _harness.AddInvoice(_supplier);
        var second = new PassiveInvoiceWithholding(invoice.Id, _supplier, "RT03", 4m, 40m);
        _harness.Withholdings.Items.Add(second);
        _ = _harness.AddPayment(invoice, 1020m, TenthOfMarch);

        var calculated = await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None);

        Assert.Equal(["RT01", "RT03"], calculated.Lines.Select(l => l.WithholdingType));
        Assert.Equal((240m, 200m), (calculated.Settlement.TotalWithheld, calculated.Settlement.TotalF24));
    }

    [Fact]
    public async Task CalculateAsync_CalculatingAgainReplacesTheLines()
    {
        var invoice = _harness.AddInvoice(_supplier);
        _ = _harness.AddPayment(invoice, 510m, TenthOfMarch);
        var first = await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None);
        _ = _harness.AddPayment(invoice, 510m, new DateOnly(2026, 3, 20));

        var second = await _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None);

        Assert.Same(first.Settlement, second.Settlement);
        Assert.Equal(2, _harness.Lines.Items.Count);
        Assert.Equal(200m, second.Settlement.TotalWithheld);
        _ = Assert.Single(_harness.Settlements.Items);
    }

    [Fact]
    public async Task CalculateAsync_APaidSettlementIsRefused()
    {
        var settlement = _harness.AddSettlement();
        settlement.MarkPaid(new DateOnly(2026, 4, 16), null, null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Calculation.CalculateAsync(2026, 3, CancellationToken.None));

        Assert.Contains("month", error.Errors.Keys);
    }

    [Fact]
    public async Task CalculateAsync_AMonthWithoutPaymentsGivesAnEmptySettlement()
    {
        var calculated = await _harness.Calculation.CalculateAsync(2026, 5, CancellationToken.None);

        Assert.Empty(calculated.Lines);
        Assert.Equal(new DateOnly(2026, 6, 16), calculated.Settlement.DueDate);
    }
}
