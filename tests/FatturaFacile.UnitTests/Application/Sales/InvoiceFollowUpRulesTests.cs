// <copyright file="InvoiceFollowUpRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Sales.CrossBorder;
using FatturaFacile.Application.Sales.Reminders;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Sales;

/// <summary>
/// The cross-border, customs origin and dunning rules of the sales invoices.
/// </summary>
public sealed class InvoiceFollowUpRulesTests
{
    private static readonly DateOnly Today = new(2026, 4, 10);

    [Theory]
    [InlineData("IT", "IT", true, false, CrossBorderVatRegimeResolver.Domestic)]
    [InlineData("", "IT", true, false, CrossBorderVatRegimeResolver.Domestic)]
    [InlineData("IT", null, true, false, CrossBorderVatRegimeResolver.Domestic)]
    [InlineData("IT", "de", true, false, CrossBorderVatRegimeResolver.IntraEuSupply)]
    [InlineData("IT", "DE", false, false, CrossBorderVatRegimeResolver.Domestic)]
    [InlineData("IT", "DE", true, true, CrossBorderVatRegimeResolver.IntraEuReverseCharge)]
    [InlineData("CH", "IT", true, false, CrossBorderVatRegimeResolver.SwissExportExempt)]
    [InlineData("CH", "IT", true, true, CrossBorderVatRegimeResolver.SwissImportTax)]
    [InlineData("IT", "CH", true, false, CrossBorderVatRegimeResolver.ItalianExport)]
    [InlineData("IT", "CH", true, true, CrossBorderVatRegimeResolver.ImportCustomsVat)]
    [InlineData("US", "CH", true, false, CrossBorderVatRegimeResolver.ExportExempt)]
    public void Regime_FollowsTheCountries(string? tenant, string? other, bool taxable, bool purchase, string expected) =>
        Assert.Equal(expected, CrossBorderVatRegimeResolver.Resolve(tenant, other, taxable, purchase).Regime);

    [Fact]
    public void Readiness_OfADomesticDocument_HasNothingToCheck()
    {
        var outcome = CrossBorderReadinessRules.Check("IT", "IT", incoterm: null, [Line()]);

        Assert.False(outcome.CrossBorder);
        Assert.True(outcome.Ready);
        Assert.Null(outcome.Regime);
    }

    [Theory]
    [InlineData(null, "incoterm_missing")]
    [InlineData("XXX", "incoterm_invalid")]
    public void Readiness_ChecksTheIncotermAndTheGoodsLines(string? incoterm, string header)
    {
        var goods = Line();
        goods.SetProduct(Guid.CreateVersion7());
        var coded = Line();
        coded.SetCustoms("84137081", "CH", originType: null, madeInLabel: null);

        var outcome = CrossBorderReadinessRules.Check("CH", "IT", incoterm, [Line(), goods, coded]);

        Assert.False(outcome.Ready);
        Assert.Equal(
            [(header, null), ("hs_code_missing", 1), ("origin_country_missing", 1), ("net_weight_missing", 1), ("net_weight_missing", 2)],
            outcome.Issues.Select(i => (i.Code, i.Line)));
    }

    [Fact]
    public void Readiness_OfAServiceWithAValidIncoterm_IsReady() =>
        Assert.True(CrossBorderReadinessRules.Check("CH", "IT", "DAP", [Line()]).Ready);

    [Theory]
    [InlineData("it-CH", "it")]
    [InlineData("DE", "de")]
    [InlineData("es", "en")]
    [InlineData("", "en")]
    [InlineData(null, "en")]
    public void Language_IsOneOfTheFour(string? locale, string expected) => Assert.Equal(expected, CustomsOriginRules.Language(locale));

    [Fact]
    public void Origin_PrefersTheAgreementOfTheInvoiceAndRex()
    {
        var first = Agreement("A", rex: false);
        var chosen = Agreement("B", rex: true);
        var tenant = Exporter();
        tenant.ChangeRexExporterNumber("REX-1");
        var invoice = Document("EUR");
        invoice.ApplyOriginDeclaration(chosen.Id, null, false);

        var outcome = CustomsOriginRules.Evaluate(new CustomsOriginInput(invoice, [Preferential(7000m)], tenant, "no", [first, chosen], null));

        Assert.Same(chosen, outcome.Agreement);
        Assert.Equal(("REX-1", "rex"), (outcome.AuthorizationNumber, outcome.AuthorizationType));
        Assert.True(outcome.AboveThreshold);
        Assert.True(outcome.DeclarationAllowed);
        Assert.Equal("Auth REX-1 Schweiz", CustomsOriginRules.Declaration(outcome, "de"));
    }

    [Fact]
    public void Origin_AboveTheThresholdWithoutAuthorization_AllowsNoDeclaration()
    {
        var outcome = CustomsOriginRules.Evaluate(new CustomsOriginInput(Document("CHF"), [Preferential(11000m)], Exporter(), "NO", [Agreement("A")], " "));

        Assert.Equal(10300m, outcome.Threshold);
        Assert.False(outcome.DeclarationAllowed);
        Assert.True(outcome.DutyExemptionEligible);
        Assert.Null(CustomsOriginRules.Declaration(outcome, "en"));
    }

    [Fact]
    public void Origin_InAnotherCurrency_ComparesTheConvertedValueWithTheCompanyThreshold()
    {
        var invoice = Document("USD");
        invoice.SetExchangeRate(2m, "manual");

        var outcome = CustomsOriginRules.Evaluate(new CustomsOriginInput(invoice, [Preferential(4000m)], Exporter(), "NO", [Agreement("A")], "X-9"));

        Assert.Equal("CHF", outcome.ThresholdCurrency);
        Assert.False(outcome.AboveThreshold);
        Assert.Equal(("X-9", "approved_exporter"), (outcome.AuthorizationNumber, outcome.AuthorizationType));
    }

    [Fact]
    public void Origin_UsesTheApprovedExporterNumberOfTheCompany()
    {
        var tenant = Exporter();
        tenant.ChangeCustomsApprovedExporterNumber("AE-1");

        var outcome = CustomsOriginRules.Evaluate(new CustomsOriginInput(Document("EUR"), [Preferential(10m)], tenant, "NO", [Agreement("A")], null));

        Assert.Equal(("AE-1", "approved_exporter"), (outcome.AuthorizationNumber, outcome.AuthorizationType));
    }

    [Theory]
    [InlineData("CH")]
    [InlineData("")]
    [InlineData("US")]
    public void Origin_WithoutACoveringAgreement_QualifiesForNothing(string importer)
    {
        var outcome = CustomsOriginRules.Evaluate(new CustomsOriginInput(Document("EUR"), [Preferential(10m)], Exporter(), importer, [Agreement("A")], null));

        Assert.Null(outcome.Agreement);
        Assert.Null(outcome.Threshold);
        Assert.False(outcome.AboveThreshold);
        Assert.False(outcome.DutyExemptionEligible);
        Assert.Null(CustomsOriginRules.Declaration(outcome, "en"));
    }

    [Fact]
    public void Declaration_FallsBackToEnglishAndNeedsATemplate()
    {
        var outcome = CustomsOriginRules.Evaluate(new CustomsOriginInput(Document("EUR"), [Preferential(10m)], Exporter(), "NO", [Agreement("A")], null));
        var bare = new FreeTradeAgreement("Z");

        Assert.Equal("Goods Switzerland", CustomsOriginRules.Declaration(outcome, "en"));
        Assert.Null(CustomsOriginRules.Declaration(outcome with { Agreement = bare }, "fr"));
    }

    [Theory]
    [InlineData("EUR", "2026-03-31", "122", "5", "0.17")]
    [InlineData("CHF", "2026-03-31", "122", "5", "0.15")]
    [InlineData("EUR", "2026-04-10", "122", "5", "0")]
    [InlineData("EUR", "2026-03-31", "0", "5", "0")]
    [InlineData("EUR", "2026-03-31", "122", "0", "0")]
    [InlineData("EUR", null, "122", "5", "0")]
    public void Interest_IsProRataOnTheOverdueDays(string currency, string? due, string outstanding, string rate, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            DefaultInterest.Compute(
                decimal.Parse(outstanding, CultureInfo.InvariantCulture),
                decimal.Parse(rate, CultureInfo.InvariantCulture),
                due is null ? null : DateOnly.Parse(due, CultureInfo.InvariantCulture),
                Today,
                currency));

    [Fact]
    public void Settings_DefaultToTheLaravelValues()
    {
        var settings = PaymentReminderSettings.From(Exporter());

        Assert.Equal(3, settings.MaxLevel);
        Assert.Equal(5m, settings.InterestRatePercent);
        Assert.Equal([0m, 20m, 50m], new[] { 1, 2, 3 }.Select(settings.Fee));
    }

    [Fact]
    public void Settings_ReadTheInvoicePreferences()
    {
        var tenant = Exporter();
        _ = tenant.UpdatePreferences("invoice", new Dictionary<string, JsonElement>(StringComparer.Ordinal)
        {
            ["reminder_max_level"] = JsonSerializer.SerializeToElement(2),
            ["reminder_interest_rate_percent"] = JsonSerializer.SerializeToElement("7.5"),
            ["reminder_level_2_fee"] = JsonSerializer.SerializeToElement(12.5m),
            ["reminder_level_1_fee"] = JsonSerializer.SerializeToElement("abc"),
        });

        var settings = PaymentReminderSettings.From(tenant);

        Assert.Equal(2, settings.MaxLevel);
        Assert.Equal(7.5m, settings.InterestRatePercent);
        Assert.Equal(12.5m, settings.Fee(2));
        Assert.Equal(0m, settings.Fee(1));
    }

    [Fact]
    public void Reminder_TotalsWhatItClaims()
    {
        var reminder = new PaymentReminder(Guid.CreateVersion7(), 1, "a@example.test");

        reminder.Claim(100m, 20m, 5m, 1.25m);
        reminder.AttachQrBill(null);

        Assert.Equal(121.25m, reminder.TotalClaimedAmount);
        Assert.True(reminder.QrBillAttached);
        Assert.Equal(PaymentReminder.QueuedStatus, reminder.Status);
        Assert.Throws<ArgumentOutOfRangeException>(() => new PaymentReminder(Guid.CreateVersion7(), 0, "a@example.test"));
    }

    private static InvoiceItem Line() => new(Guid.CreateVersion7(), "Service", 1m, 10m, 0m);

    private static InvoiceItem Preferential(decimal total)
    {
        var item = Line();
        item.SetCustoms("84137081", "CH", InvoiceItem.OriginPreferential, madeInLabel: null);
        item.SetAmounts(0m, total);
        return item;
    }

    private static Tenant Exporter() => new("Acme", "Acme SA", "CH", "CHF");

    private static Invoice Document(string currency) => new(Guid.CreateVersion7(), "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), currency);

    private static FreeTradeAgreement Agreement(string code, bool rex = false)
    {
        var agreement = new FreeTradeAgreement(code);
        agreement.SetPartnerCountries(["CH", "NO"]);
        agreement.SetThresholds(6000m, 10300m);
        agreement.SetExporterSupport(approvedExporter: true, rex);
        agreement.SetDeclarationTemplates(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Auth {customs_auth_number} {preferential_origin}" });
        agreement.SetDeclarationTemplatesNoAuth(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Goods {preferential_origin}" });
        return agreement;
    }
}
