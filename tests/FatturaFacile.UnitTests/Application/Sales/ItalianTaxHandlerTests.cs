// <copyright file="ItalianTaxHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Tax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sales.Fiscal;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales;

/// <summary>
/// Tests of the Italian tax preview and reports.
/// </summary>
public sealed class ItalianTaxHandlerTests
{
    private static readonly FiscalPreviewItem Item = new() { Quantity = 1m, UnitPrice = 1000m, TaxRate = 22m };

    private readonly ItalianTaxHarness _harness = new();

    [Fact]
    public async Task Limits_FollowTheirPrecedence()
    {
        var reference = await _harness.Enasarco.LimitsAsync(2030, CancellationToken.None);
        var missing = await Assert.ThrowsAsync<FieldRuleViolationException>(() => _harness.Enasarco.LimitsAsync(2023, CancellationToken.None));
        _harness.Limits.Items.Add(new EnasarcoAnnualLimit(2025, 9m, 100m, 5000m));
        var shared = await _harness.Enasarco.LimitsAsync(2025, CancellationToken.None);
        var parameter = new EnasarcoParameter(2024, "multi_mandate");
        parameter.Apply(17m, 50m, 30000m, 450m, "test");
        _harness.Parameters.Items.Add(parameter);
        var parameters = await _harness.Enasarco.LimitsAsync(2025, CancellationToken.None);
        var own = new EnasarcoAnnualLimit(2025, 10m, 200m, 6000m);
        own.AssignTenant(_harness.Tenant.Id);
        _harness.Limits.Items.Add(own);
        var tenantRow = await _harness.Enasarco.LimitsAsync(2025, CancellationToken.None);

        Assert.Equal(new EnasarcoYearLimits(8.75m, 439m, 28000m), reference);
        Assert.Equal((EnasarcoYearService.NotConfigured, "enasarco"), (missing.Code, missing.Field));
        Assert.Equal(new EnasarcoYearLimits(9m, 100m, 5000m), shared);
        Assert.Equal(new EnasarcoYearLimits(8.50m, 450m, 30000m), parameters);
        Assert.Equal(new EnasarcoYearLimits(10m, 200m, 6000m), tenantRow);
    }

    [Fact]
    public async Task Status_SubtractsCreditNotes()
    {
        var contact = _harness.AddPerson();
        AddSale(contact.Id, "S-1", "standard", new InvoiceFiscalCharges(false, null, 1000m, 87.50m));
        AddSale(contact.Id, "S-2", "standard", new InvoiceFiscalCharges(false, null, null, 0m, EnasarcoBase: 200m));
        AddSale(contact.Id, "N-1", "credit_note", new InvoiceFiscalCharges(false, null, 100m, 7.50m));
        var handler = new GetTaxEnasarcoStatusQueryHandler(_harness.Enasarco);

        var status = await handler.Handle(new(contact.Id, 2025), CancellationToken.None);

        Assert.Equal((1100m, 80m, 26900m, 359m), (status.YtdCommissions, status.YtdContributions, status.RemainingCap, status.Shortfall));
    }

    [Fact]
    public async Task Resolver_AppliesTheTenantDefaults()
    {
        _harness.SetFiscalPreferences(
                                 /*lang=json,strict*/
                                 """{"default_fund":{"type":"tc04","percent":"4","vat_rate":10,"natura":"n4","withholding_applies":1},"default_withholding":{"rate":20},"enasarco_enabled":true,"stamp_duty_charge_mode":"issuer"}""");

        var input = await _harness.Resolver.ResolveAsync(new PreviewItalianFiscalQuery { Items = [Item] }, CancellationToken.None);

        Assert.Equal(new ItalianFiscalFund("TC04", 4m, 10m, "N4", WithholdingApplies: true), input.Fund);
        Assert.Equal(new ItalianFiscalWithholding("RT01", "A", 20m), input.Withholding);
        Assert.Equal((8.75m, 28000m, false, "RF01"), (input.Enasarco!.Rate, input.Enasarco.AnnualMaximumCommission, input.StampDutyChargedToCustomer, input.Regime));
    }

    [Fact]
    public async Task Resolver_LetsTheRequestOverrideAndDisableTheDefaults()
    {
        _harness.SetFiscalPreferences(/*lang=json,strict*/ """{"regime_fiscale":"rf19","default_fund":{"enabled":false},"default_withholding":{"rate":20},"enasarco_enabled":true}""");
        var request = new PreviewItalianFiscalQuery
        {
            Items = [Item],
            VatPayability = "S",
            Enasarco = new Optional<FiscalPreviewEnasarco?>(new FiscalPreviewEnasarco { Enabled = false }),
        };

        var flatRate = await _harness.Resolver.ResolveAsync(request, CancellationToken.None);
        var overridden = await _harness.Resolver.ResolveAsync(
            request with
            {
                Date = new DateTime(2025, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                Fund = new Optional<FiscalPreviewFund?>(new FiscalPreviewFund { Type = "TC22", Percent = 4m }),
                Withholding = new Optional<FiscalPreviewWithholding?>(value: null),
                Enasarco = new Optional<FiscalPreviewEnasarco?>(new FiscalPreviewEnasarco { Rate = 5.005m, Reason = "a" }),
                StampDutyChargedToCustomer = false,
            },
            CancellationToken.None);

        Assert.Equal(("RF19", true, null, null, null), (flatRate.Regime, flatRate.SplitPayment, flatRate.Fund, flatRate.Withholding, flatRate.Enasarco));
        Assert.Equal((4m, 5.01m, "A", false), (overridden.Fund!.Percent, overridden.Enasarco!.Rate, overridden.Enasarco.Reason, overridden.StampDutyChargedToCustomer));
    }

    [Fact]
    public async Task Preview_TranslatesTheWarnings()
    {
        var translator = new Mock<ITranslator>();
        _ = translator
            .Setup(t => t.TranslateAsync("tax.warnings.split_payment_customer", null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync("Check the customer");
        var handler = new PreviewItalianFiscalQueryHandler(_harness.Resolver, translator.Object);

        var preview = await handler.Handle(
            new PreviewItalianFiscalQuery { Items = [Item, Item with { TaxRate = 0m }], SplitPayment = true },
            CancellationToken.None);

        Assert.Equal(["Line 2 has a 0% VAT rate without a natura code.", "Check the customer"], preview.Warnings);
        Assert.Equal((2000m, 220m, 2000m, 2), (preview.Totals.Net, preview.Totals.SplitPaymentVat, preview.Totals.Due, preview.Lines.Count));
        Assert.Null(preview.Fund);
        Assert.Null(preview.Withholding);
        Assert.Null(preview.Enasarco);
    }

    [Fact]
    public async Task PreviewValidator_ReportsEveryField()
    {
        var validator = new PreviewItalianFiscalQueryValidator(_harness.Contacts);
        var request = new PreviewItalianFiscalQuery
        {
            ContactRequired = true,
            VatPayability = "X",
            Items = [new FiscalPreviewItem { Description = new string('x', 1001), Quantity = 0m, UnitPrice = -1m, DiscountPercentage = 101m, Nature = "N9" }],
            Fund = new Optional<FiscalPreviewFund?>(new FiscalPreviewFund { VatRate = 101m }),
            Withholding = new Optional<FiscalPreviewWithholding?>(new FiscalPreviewWithholding { Type = "RT99" }),
            Enasarco = new Optional<FiscalPreviewEnasarco?>(new FiscalPreviewEnasarco { Rate = -1m, Reason = "??" }),
        };

        var result = await validator.ValidateAsync(request, CancellationToken.None);
        var unknown = await validator.ValidateAsync(new PreviewItalianFiscalQuery { ContactId = Guid.CreateVersion7() }, CancellationToken.None);

        Assert.Equal(
            [
                "contact_id", "enasarco.rate", "enasarco.reason", "fund.percent", "fund.type", "fund.vat_rate", "items.0.description", "items.0.discount_percentage",
                "items.0.natura", "items.0.quantity", "items.0.tax_rate", "items.0.unit_price", "vat_payability", "withholding.rate", "withholding.reason", "withholding.type",
            ],
            result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["contact_id", "items"], unknown.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task ReportValidators_CheckYearQuarterAndFormat()
    {
        var contact = _harness.AddPerson();

        var stamp = await new GetStampDutyQuarterlyReportQueryValidator().ValidateAsync(new GetStampDutyQuarterlyReportQuery(1999, 5, "xml"), CancellationToken.None);
        var withholding = await new GetTaxWithholdingReportQueryValidator().ValidateAsync(new GetTaxWithholdingReportQuery(null, "csv"), CancellationToken.None);
        var status = await new GetTaxEnasarcoStatusQueryValidator(_harness.Contacts).ValidateAsync(new GetTaxEnasarcoStatusQuery(null, 2101), CancellationToken.None);
        var valid = await new GetTaxEnasarcoStatusQueryValidator(_harness.Contacts).ValidateAsync(new GetTaxEnasarcoStatusQuery(contact.Id, 2025), CancellationToken.None);

        Assert.Equal(["year", "quarter", "format"], stamp.Errors.Select(e => e.PropertyName));
        Assert.Equal(["year"], withholding.Errors.Select(e => e.PropertyName));
        Assert.Equal(["contact_id", "year"], status.Errors.Select(e => e.PropertyName));
        Assert.True(valid.IsValid);
    }

    [Theory]
    [InlineData(1, "2521", "2025-05-31", true)]
    [InlineData(2, "2522", "2025-09-30", true)]
    [InlineData(3, "2523", "2025-11-30", false)]
    [InlineData(4, "2524", "2026-02-28", false)]
    public async Task StampDuty_ReportsTheF24Data(int quarter, string code, string due, bool deferrable)
    {
        var handler = new GetStampDutyQuarterlyReportQueryHandler(_harness.Invoices, _harness.Contacts);

        var report = await handler.Handle(new(2025, quarter, null), CancellationToken.None);

        Assert.Equal((code, due, deferrable, 0), (report.F24.Tributo, report.F24.DueDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), report.F24.Deferrable, report.Count));
    }

    [Fact]
    public async Task StampDuty_ExcludesCreditNotesAndProformas_AndWritesTheCsv()
    {
        var contact = _harness.AddPerson();
        AddSale(contact.Id, "S-1", "standard", new InvoiceFiscalCharges(true, null, null, 0m));
        AddSale(contact.Id, "S-2", "standard", new InvoiceFiscalCharges(true, 5000m, null, 0m));
        AddSale(contact.Id, "N-1", "credit_note", new InvoiceFiscalCharges(true, null, null, 0m));
        AddSale(contact.Id, "P-1", "proforma", new InvoiceFiscalCharges(true, null, null, 0m));
        AddSale(contact.Id, "S-3", "standard", new InvoiceFiscalCharges(false, null, null, 0m));
        var handler = new GetStampDutyQuarterlyReportQueryHandler(_harness.Invoices, _harness.Contacts);

        var report = await handler.Handle(new(2025, 1, "csv"), CancellationToken.None);

        Assert.Equal((2, 5002m, false), (report.Count, report.TotalAmount, report.F24.Deferrable));
        Assert.Equal(
            "invoice_number,date,customer,amount\nS-1,2025-02-05,\"Mario Rossi\",2.00\nS-2,2025-02-05,\"Mario Rossi\",5000.00\nTOTAL,,\"F24 2521 due 2025-05-31\",5002.00\n",
            Encoding.UTF8.GetString(TaxReportCsvWriter.Write(report)));
    }

    [Fact]
    public async Task Withholdings_AreReportedByPaymentYear()
    {
        var contact = _harness.AddPerson();
        var paid = AddPurchase(contact.Id, "P-1", 1000m, isPaid: true);
        AddWithholding(paid, "RT01", 200m);
        AddWithholding(paid, "RT02", 10m);
        AddWithholding(paid, "RT04", 99m);
        var open = AddPurchase(contact.Id, "P-2", 100m, isPaid: false);
        AddWithholding(open, "RT01", 20m);
        var handler = new GetTaxWithholdingReportQueryHandler(_harness.Withholdings, _harness.PassiveInvoices, _harness.SupplierPayments, _harness.Contacts);

        var report = await handler.Handle(new(2025, null), CancellationToken.None);
        var other = await handler.Handle(new(2024, null), CancellationToken.None);

        var supplier = Assert.Single(report.Suppliers);
        Assert.Equal(("Mario Rossi", 1, 1000m, 2000m, 210m), (supplier.Name, supplier.Invoices, supplier.GrossPaid, supplier.Taxable, supplier.Withheld));
        Assert.Equal(("P-2", 20m), (Assert.Single(report.UnpaidWithholdings).InvoiceNumber, report.UnpaidWithholdings[0].Withheld));
        Assert.Empty(other.Suppliers);
        Assert.Empty(other.UnpaidWithholdings);
        Assert.EndsWith("TOTAL,,,,,1000.00,2000.00,210.00\n", Encoding.UTF8.GetString(TaxReportCsvWriter.Write(report)), StringComparison.Ordinal);
    }

    private void AddSale(Guid contact, string number, string type, InvoiceFiscalCharges charges)
    {
        var invoice = new Invoice(contact, number, type, new DateOnly(2025, 2, 5), "EUR");
        invoice.RecordFiscalCharges(charges);
        _harness.Invoices.Items.Add(invoice);
    }

    private PassiveInvoice AddPurchase(Guid supplier, string number, decimal net, bool isPaid)
    {
        var invoice = new PassiveInvoice(supplier, number, new DateOnly(2025, 2, 1));
        invoice.SetAmounts(net, net, 0m, 0m, 0m, 0m);
        if (isPaid)
        {
            invoice.MarkPaid();
            _harness.SupplierPayments.Items.Add(new SupplierPayment(invoice.Id, net, new DateOnly(2025, 3, 1), SupplierPayment.PaymentType));
        }

        _harness.PassiveInvoices.Items.Add(invoice);
        return invoice;
    }

    private void AddWithholding(PassiveInvoice invoice, string type, decimal amount)
    {
        var withholding = new PassiveInvoiceWithholding(invoice.Id, invoice.SupplierId, type, 20m, amount);
        withholding.SetDetails("A", invoice.TotalNet, withheldYear: null);
        _harness.Withholdings.Items.Add(withholding);
    }
}
