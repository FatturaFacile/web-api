// <copyright file="InvoiceFiscalApplierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceFiscalApplierTests
{
    private static readonly DateOnly Date = new(2026, 3, 1);

    private readonly InvoiceHarness _harness = new();
    private readonly Guid _contact = Guid.NewGuid();

    [Theory]
    [InlineData("77.47", false, "77.47")]
    [InlineData("77.48", true, "79.48")]
    [InlineData("1000", true, "1002")]
    public async Task ApplyAsync_ChargesTheStampDutyStrictlyAboveTheThreshold(string net, bool due, string gross)
    {
        var invoice = Sale(vatNature: "N2.2");

        await ApplyAsync(invoice, (0m, decimal.Parse(net, System.Globalization.CultureInfo.InvariantCulture)));

        Assert.Equal((due, decimal.Parse(gross, System.Globalization.CultureInfo.InvariantCulture)), (invoice.StampDutyApplied, invoice.TotalGross));
    }

    [Theory]
    [InlineData("N1", true)]
    [InlineData("N3.1", true)]
    [InlineData("N4", true)]
    [InlineData("N6.1", false)]
    [InlineData("N7", false)]
    [InlineData(null, false)]
    public async Task ApplyAsync_DecidesTheStampDutyFromTheNature(string? nature, bool due)
    {
        var invoice = Sale(vatNature: nature);

        await ApplyAsync(invoice, (0m, 100m));

        Assert.Equal(due, invoice.StampDutyApplied);
        Assert.Equal(due ? 2m : null, invoice.StampDutyAmount);
    }

    [Fact]
    public async Task ApplyAsync_CountsOnlyTheLinesWithoutVat()
    {
        AddTenant(("sdi_zero_rate_nature", "N2.2"));
        var invoice = Sale();

        await ApplyAsync(invoice, (22m, 500m), (0m, 77.47m));

        Assert.False(invoice.StampDutyApplied);
    }

    [Theory]
    [InlineData("sdi_zero_rate_nature", "N2.2")]
    [InlineData("regime_fiscale", "RF19")]
    public async Task ApplyAsync_UsesTheTenantSettings(string key, string value)
    {
        AddTenant((key, value));
        var invoice = Sale();

        await ApplyAsync(invoice, (0m, 200m));

        Assert.Equal((true, 202m, 202m), (invoice.StampDutyApplied, invoice.TotalGross, invoice.AmountDue));
    }

    [Fact]
    public async Task ApplyAsync_ChargesTheStampDuty_ForADeclarationOfIntent()
    {
        var invoice = Sale();
        invoice.LinkDeclaration(Guid.NewGuid());

        await ApplyAsync(invoice, (0m, 200m));

        Assert.Equal((true, 202m), (invoice.StampDutyApplied, invoice.TotalGross));
    }

    [Fact]
    public async Task ApplyAsync_KeepsAnAbsorbedStampDutyOutOfTheTotal()
    {
        var invoice = Sale(vatNature: "N4", stampCharged: false);

        await ApplyAsync(invoice, (0m, 100m));

        Assert.Equal((true, 2m, 100m, 100m), (invoice.StampDutyApplied, invoice.StampDutyAmount, invoice.TotalGross, invoice.AmountDue));
    }

    [Fact]
    public async Task ApplyAsync_KeepsAStatedStampDutyOnATaxedDocument()
    {
        var invoice = Sale(stamp: true);

        await ApplyAsync(invoice, (22m, 50.01m), (22m, 50.01m));

        // VAT of the whole rate group: 100.02 * 22% = 22.0044.
        Assert.Equal((22m, 124.02m), (invoice.TotalTax, invoice.TotalGross));
    }

    [Theory]
    [InlineData("N2.2", 22, InvoiceFiscalApplier.NatureWithVatMessage)]
    [InlineData("N3.5", 0, InvoiceFiscalApplier.DeclarationNatureMessage)]
    public async Task ApplyAsync_RefusesAnInconsistentNature(string nature, int rate, string message)
    {
        var invoice = Sale(vatNature: nature);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ApplyAsync(invoice, (rate, 100m)));

        Assert.Equal(message, Assert.Single(error.Errors[InvoiceFiscalApplier.InvoiceField]));
    }

    [Fact]
    public async Task ApplyAsync_LeavesADocumentWithoutLinesAlone()
    {
        AddTenant(("regime_fiscale", "RF19"));
        var invoice = Sale(stamp: true);
        invoice.SetTotals(100m, 0m, 100m, 22m, 122m);

        await ApplyAsync(invoice);

        Assert.Equal((22m, 122m), (invoice.TotalTax, invoice.TotalGross));
    }

    [Theory]
    [InlineData(InvoiceTypes.Proforma, "IT")]
    [InlineData("self", "IT")]
    [InlineData(InvoiceTypes.Standard, "CH")]
    public async Task ApplyAsync_SkipsDocumentsThatAreNotItalianSales(string type, string jurisdiction)
    {
        var self = string.Equals(type, "self", StringComparison.Ordinal);
        var invoice = Sale(type: self ? InvoiceTypes.Standard : type, vatNature: "N2.2");
        invoice.SetFiscalFlags(jurisdiction, splitPayment: false, reverseCharge: false);
        if (self)
        {
            invoice.MarkSelfInvoice("TD17", Guid.NewGuid(), vatNature: null);
        }

        await ApplyAsync(invoice, (0m, 500m));

        Assert.False(invoice.StampDutyApplied);
    }

    [Fact]
    public async Task ApplyAsync_RespectsTheAnnualCeiling()
    {
        Posted("single_mandate", commissions: 40_000m, contribution: 3_500m);
        var invoice = Sale(agent: "single_mandate");

        await ApplyAsync(invoice, (22m, 20_000m));

        // 46000 - 40000 = 6000 of room, 8.75% of it.
        Assert.Equal((6_000m, 525m, 8.75m), (invoice.EnasarcoBase, invoice.EnasarcoAmount, invoice.EnasarcoPercent));
        Assert.Equal((24_400m, 23_875m, 23_875m), (invoice.TotalGross, invoice.AmountDue, invoice.ReceivableAmount));
    }

    [Fact]
    public async Task ApplyAsync_ContributesNothingOnceTheCeilingIsUsed()
    {
        Posted("single_mandate", commissions: 50_000m, contribution: 4_025m);
        var invoice = Sale(agent: "single_mandate");

        await ApplyAsync(invoice, (22m, 100m));

        Assert.Equal((0m, 0m), (invoice.EnasarcoBase, invoice.EnasarcoAmount));
    }

    [Theory]
    [InlineData("0", "439")]
    [InlineData("400", "87.50")]
    [InlineData("200", "239")]
    public async Task ApplyAsync_TopsUpToTheMinimumOfTheYear(string alreadyContributed, string expected)
    {
        Posted("multi_mandate", commissions: 100m, contribution: decimal.Parse(alreadyContributed, System.Globalization.CultureInfo.InvariantCulture));
        var invoice = Sale(agent: "multi_mandate");

        await ApplyAsync(invoice, (22m, 1_000m));

        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), invoice.EnasarcoAmount);
    }

    [Fact]
    public async Task ApplyAsync_RoundsTheContributionToTheCent()
    {
        var invoice = Sale(agent: "multi_mandate");

        await ApplyAsync(invoice, (22m, 12_345.67m));

        Assert.Equal(1_080.25m, invoice.EnasarcoAmount);
    }

    [Fact]
    public async Task ApplyAsync_UsesTheAgentTypeOfTheTenantAndItsOwnParameters()
    {
        AddTenant(("enasarco_agent_type", "single_mandate"));
        var parameter = new EnasarcoParameter(2026, "single_mandate");
        parameter.Apply(17m, 50m, 40_000m, 0m, "circular");
        _harness.EnasarcoParameters.Items.Add(parameter);
        var invoice = Sale(enasarco: true);

        await ApplyAsync(invoice, (22m, 1_000m));

        Assert.Equal(("single_mandate", 8.5m, 85m), (invoice.EnasarcoAgentType, invoice.EnasarcoPercent, invoice.EnasarcoAmount));
    }

    [Theory]
    [InlineData(null, 2026)]
    [InlineData("single_mandate", 2030)]
    [InlineData("single_mandate", 2023)]
    public async Task ApplyAsync_RefusesAYearWithoutParameters(string? agent, int year)
    {
        var invoice = Sale(enasarco: true, agent: agent, date: new DateOnly(year, 3, 1));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ApplyAsync(invoice, (22m, 100m)));

        Assert.True(error.Errors.ContainsKey(InvoiceFiscalApplier.InvoiceField));
    }

    [Fact]
    public async Task ApplyAsync_GivesACreditNoteTheProportionalShare()
    {
        var original = Posted("single_mandate", commissions: 20_000m, contribution: 1_750m, net: 20_000m);
        var note = Sale(type: InvoiceTypes.CreditNote);
        note.SetSources(quoteId: null, salesOrderId: null, deliveryNoteId: null, proformaId: null, original.Id);
        note.SetTotals(6_666.67m, 0m, 6_666.67m, 1_466.67m, 8_133.34m);

        await ApplyAsync(note, (22m, 6_666.67m));

        Assert.Equal((true, 6_666.67m, 583.33m, 7_550.01m), (note.EnasarcoEnabled, note.EnasarcoBase, note.EnasarcoAmount, note.AmountDue));
    }

    [Fact]
    public async Task ApplyAsync_RefusesACreditNoteStatingAContributionItsInvoiceLacks()
    {
        var note = Sale(type: InvoiceTypes.CreditNote, enasarco: true);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ApplyAsync(note, (22m, 10m)));

        Assert.Equal(InvoiceFiscalApplier.CreditNoteAdjustmentMessage, Assert.Single(error.Errors[InvoiceFiscalApplier.InvoiceField]));
    }

    [Fact]
    public async Task ApplyAsync_MakesTheCreditNoteOfASplitPaymentInvoiceSplitPaymentToo()
    {
        var original = Sale();
        original.SetFiscalFlags(Invoice.JurisdictionItaly, splitPayment: true, reverseCharge: false);
        _harness.Invoices.Items.Add(original);
        var note = Sale(type: InvoiceTypes.CreditNote);
        note.SetSources(quoteId: null, salesOrderId: null, deliveryNoteId: null, proformaId: null, original.Id);

        await ApplyAsync(note, (22m, 100m));

        Assert.True(note.SplitPayment);
    }

    [Fact]
    public async Task ApplyAsync_PutsNoStampDutyOnACreditNote()
    {
        var note = Sale(type: InvoiceTypes.CreditNote, vatNature: "N2.2");

        await ApplyAsync(note, (0m, 500m));

        Assert.False(note.StampDutyApplied);
    }

    private Invoice Sale(
        string type = InvoiceTypes.Standard,
        string? vatNature = null,
        bool stamp = false,
        bool stampCharged = true,
        bool enasarco = false,
        string? agent = null,
        DateOnly? date = null)
    {
        var invoice = new Invoice(_contact, "INV-" + Guid.NewGuid().ToString("N"), type, date ?? Date, "EUR");
        invoice.AssignTenant(_harness.Sales.TenantId);
        invoice.SetFiscalFlags("IT", splitPayment: false, reverseCharge: false);
        invoice.SetFiscalOptions(stamp, stampCharged, enasarco || agent is not null, agent);
        invoice.SetVatNature(vatNature);
        return invoice;
    }

    private Invoice Posted(string agent, decimal commissions, decimal contribution, decimal net = 0m)
    {
        var invoice = Sale(agent: agent);
        invoice.SetTotals(net, 0m, net, 0m, net);
        invoice.RecordEnasarco(commissions, 8.75m, contribution);
        invoice.Issue(SalesFixtures.Now, by: null);
        _harness.Invoices.Items.Add(invoice);
        return invoice;
    }

    private void AddTenant(params (string Key, string Value)[] settings)
    {
        var tenant = new Tenant("Studio", "studio");
        tenant.MergeSettings(settings.ToDictionary(s => s.Key, s => JsonSerializer.SerializeToElement(s.Value), StringComparer.Ordinal));
        _harness.Sales.Tenants.SetupGet(t => t.TenantId).Returns(tenant.Id);
        _harness.Tenants.Items.Add(tenant);
    }

    private Task ApplyAsync(Invoice invoice, params (decimal Rate, decimal Net)[] lines) =>
        _harness.Fiscal.ApplyAsync(invoice, [.. lines.Select(l => new InvoiceTaxLine(l.Rate, l.Net))], CancellationToken.None);
}
