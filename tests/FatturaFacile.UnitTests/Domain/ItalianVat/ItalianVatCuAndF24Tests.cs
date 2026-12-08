// <copyright file="ItalianVatCuAndF24Tests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.ItalianVat;

/// <summary>
/// Tests of the CU and F24 domain rules.
/// </summary>
public sealed class ItalianVatCuAndF24Tests
{
    private static readonly ItalianVatCuRecipient Recipient = new("Rossi Mario", "RSSMRA80A01H501U", VatNumber: null, ItalianVatCuRecipient.Natural);

    private static readonly ItalianVatCuFigures Figures = new(1220m, 220m, 1000m, 200m, 40m, 1);

    [Fact]
    public void Figures_CountTheGrossOfAPaymentOnce()
    {
        var payment = Guid.CreateVersion7();

        var figures = ItalianVatCuFigures.From([Line(payment, "RT01", 200m), Line(payment, "RT03", 40m), Line(Guid.CreateVersion7(), "RT02", 100m)]);

        Assert.Equal(new ItalianVatCuFigures(2440m, 440m, 2000m, 300m, 40m, 2), figures);
    }

    [Fact]
    public void Figures_NeverReportANegativeNonTaxableAmount()
    {
        var payment = Guid.CreateVersion7();

        var figures = ItalianVatCuFigures.From([Line(payment, "RT01", 200m), Line(payment, "RT02", 200m)]);

        Assert.Equal((1220m, 2000m, 0m), (figures.Gross, figures.Taxable, figures.NonTaxable));
    }

    [Fact]
    public void Rules_AcceptAValidCertification() =>
        Assert.Empty(ItalianVatCuRules.Validate(new ItalianVatCuContent(Recipient, "A", Figures)));

    [Fact]
    public void Rules_ReportEveryProblem()
    {
        var content = new ItalianVatCuContent(Recipient with { Name = " ", TaxCode = null }, "ZZ", new ItalianVatCuFigures(0m, 0m, 1m, 2m, 0m, 1));

        var codes = ItalianVatCuRules.Validate(content).Select(i => i.Code);

        Assert.Equal(
            ["cu_tax_code_missing", "cu_reason_invalid", "cu_gross_not_positive", "cu_withheld_exceeds_taxable", "cu_taxable_exceeds_gross", "cu_name_missing"],
            codes);
    }

    [Fact]
    public void Rules_ReportAMalformedTaxCode()
    {
        var issue = Assert.Single(ItalianVatCuRules.Validate(new ItalianVatCuContent(Recipient with { TaxCode = "abc" }, "A", Figures)));

        Assert.Equal(("cu_tax_code_invalid", "ABC"), (issue.Code, issue.Params["tax_code"]));
    }

    [Fact]
    public void Certification_IsRebuiltUntilIssued()
    {
        var certification = new ItalianVatCuCertification(2025, Guid.CreateVersion7(), "A");
        var tenant = Guid.CreateVersion7();
        certification.AssignTenant(tenant);
        var longName = Recipient with { Name = new string('x', 300), VatNumber = new string('1', 20) };

        certification.Rebuild(new ItalianVatCuContent(longName, "A", Figures), valid: false, "[]");

        Assert.Equal((tenant, 200, 16, ItalianVatCuStatuses.Draft), (certification.TenantId, certification.RecipientName.Length, certification.RecipientVatNumber!.Length, certification.Status));
        Assert.Throws<InvalidOperationException>(() => certification.Issue(DateTime.UnixEpoch));

        certification.Rebuild(new ItalianVatCuContent(Recipient, "A", Figures), valid: true, "[]");
        certification.Issue(DateTime.UnixEpoch);

        Assert.Equal((true, DateTime.UnixEpoch), (certification.IsIssued, certification.IssuedAt));
        Assert.Equal(new ItalianVatCuContent(Recipient, "A", Figures), certification.Content());
        Assert.Throws<InvalidOperationException>(() => certification.Rebuild(certification.Content(), valid: true, "[]"));
    }

    [Fact]
    public void F24_FollowsThePaymentsAndKeepsThemAcrossAlignments()
    {
        var payment = new ItalianVatF24Payment(2025, 3, "1040");
        var settlement = Guid.CreateVersion7();
        payment.Align(settlement, 100m, new DateOnly(2025, 4, 16), settledInLedger: false, ledgerPaymentDate: null);
        Assert.Equal((ItalianVatF24Statuses.Due, 0m, null), (payment.Status, payment.AmountPaid, payment.PaidAt));

        payment.RecordPayment(40m, new DateOnly(2025, 4, 1), "R1");
        Assert.Equal(ItalianVatF24Statuses.Partial, payment.Status);
        payment.Align(settlement, 100m, new DateOnly(2025, 4, 16), settledInLedger: true, new DateOnly(2025, 4, 16));
        Assert.Equal((40m, new DateOnly(2025, 4, 1)), (payment.AmountPaid, payment.PaidAt));
        payment.RecordPayment(60m, new DateOnly(2025, 4, 2), reference: null);
        Assert.Equal((ItalianVatF24Statuses.Paid, "R1"), (payment.Status, payment.Reference));
        payment.RecordPayment(1m, new DateOnly(2025, 4, 3), "R2");
        Assert.Equal((ItalianVatF24Statuses.Overpaid, 101m, "R2"), (payment.Status, payment.AmountPaid, payment.Reference));
        Assert.Throws<ArgumentOutOfRangeException>(() => payment.RecordPayment(0m, new DateOnly(2025, 4, 3), reference: null));
    }

    [Fact]
    public void F24_SettledInTheLedger_IsPaidInFull()
    {
        var payment = new ItalianVatF24Payment(2025, 3, "1040");

        payment.Align(Guid.CreateVersion7(), 100m, new DateOnly(2025, 4, 16), settledInLedger: true, new DateOnly(2025, 4, 10));

        Assert.Equal((ItalianVatF24Statuses.Paid, 100m, new DateOnly(2025, 4, 10)), (payment.Status, payment.AmountPaid, payment.PaidAt));
    }

    private static WithholdingSettlementLine Line(Guid payment, string type, decimal withheld) => new(
        Guid.CreateVersion7(),
        Guid.CreateVersion7(),
        payment,
        Guid.CreateVersion7(),
        "P",
        new DateOnly(2025, 1, 1),
        type,
        new WithholdingLineAmounts("A", "1040", 1220m, 1000m, 20m, withheld, DetailAssumed: false));
}
