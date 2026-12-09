// <copyright file="AiInsightsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Insights;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiCognitive;

public sealed class AiInsightsTests
{
    private const string SwissIban = "CH93 0076 2011 6238 5295 7";

    private const string OtherIban = "CH44 3199 9123 0008 8901 2";

    [Fact]
    public async Task CashFlow_AlertsOnTheFirstDayOfTheNegativePessimisticBalance()
    {
        var h = new AiCopilotHarness();
        h.Signals
            .Setup(s => s.CashFlowAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CashFlowProjection("run-1", "CHF", 90, ["2026-06-16", "2026-06-17", "2026-06-18"], [10m, -5m, -20m], [100m, 50m, 20m], [200m, 150m, 120m]));

        var counts = await h.Insights.GenerateAsync(h.Base.UserId, default);

        Assert.Equal(1, counts.CashFlow);
        var suggestion = Assert.Single(h.Base.Suggestions.Items);
        Assert.Equal(SuggestionKinds.CashFlowAlert, suggestion.Kind);
        Assert.Equal(SuggestionPriorities.High, suggestion.Priority);
        Assert.Equal(0.8m, suggestion.Confidence);
        var payload = JsonElement.Parse(suggestion.ProposedPayloadJson);
        Assert.Equal("2026-06-17", payload.GetProperty("first_negative_date").GetString());
        Assert.Equal(-5m, payload.GetProperty("p10_balance").GetDecimal());
        Assert.Equal(50m, payload.GetProperty("p50_balance_at_date").GetDecimal());
        Assert.Equal("run-1", payload.GetProperty("run_id").GetString());
        Assert.Contains("negative on 2026-06-17", suggestion.Reasoning, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CashFlow_DoesNothingWithoutAForecastOrWithoutANegativeBalance()
    {
        var none = new AiCopilotHarness();
        var healthy = new AiCopilotHarness();
        healthy.Signals
            .Setup(s => s.CashFlowAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CashFlowProjection("run-2", "CHF", 30, ["2026-06-16"], [0m], [5m], [9m]));

        var first = await none.Insights.GenerateAsync(null, default);
        var second = await healthy.Insights.GenerateAsync(null, default);

        Assert.Equal(0, first.CashFlow);
        Assert.Equal(0, second.CashFlow);
        Assert.Empty(healthy.Base.Suggestions.Items);
    }

    [Fact]
    public async Task CashFlow_ToleratesAProjectionWithoutMedianOrDates()
    {
        var h = new AiCopilotHarness();
        h.Signals
            .Setup(s => s.CashFlowAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CashFlowProjection("run-3", "CHF", 30, [], [-1m], [], []));

        var counts = await h.Insights.GenerateAsync(null, default);

        Assert.Equal(1, counts.CashFlow);
        var payload = JsonElement.Parse(h.Base.Suggestions.Items.Single().ProposedPayloadJson);
        Assert.Equal(string.Empty, payload.GetProperty("first_negative_date").GetString());
        Assert.Equal(0m, payload.GetProperty("p50_balance_at_date").GetDecimal());
    }

    [Fact]
    public async Task LatePayment_RecommendsADunningReminderForRiskyCustomers()
    {
        var h = new AiCopilotHarness();
        var risky = Guid.NewGuid();
        var worst = Guid.NewGuid();
        h.Signals
            .Setup(s => s.PaymentBehavioursAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new PaymentBehaviour(Guid.NewGuid(), Guid.NewGuid(), "low", 1, 1m, 0.9m, 10, 100m),
                new PaymentBehaviour(Guid.NewGuid(), risky, "medium", 2, 12.5m, 0.4m, 5, 1500.456m),
                new PaymentBehaviour(Guid.NewGuid(), worst, "high", 3, 40m, 0.1m, 50, 99m),
            ]);

        var counts = await h.Insights.GenerateAsync(null, default);

        Assert.Equal(2, counts.LatePayment);
        var medium = h.Base.Suggestions.Items.Single(s => string.Equals(s.SourceReference, "late_payment:" + risky.ToString("D"), StringComparison.Ordinal));
        Assert.Equal(SuggestionKinds.LatePaymentRisk, medium.Kind);
        Assert.Equal(SuggestionPriorities.Normal, medium.Priority);
        Assert.Equal(0.7m, medium.Confidence);
        Assert.Equal(1500.46m, medium.Amount);
        Assert.Contains("pays on average 12.5 days late and is on time in 40% of the cases", medium.Reasoning, StringComparison.Ordinal);
        var high = h.Base.Suggestions.Items.Single(s => string.Equals(s.SourceReference, "late_payment:" + worst.ToString("D"), StringComparison.Ordinal));
        Assert.Equal(SuggestionPriorities.High, high.Priority);
        Assert.Equal(0.95m, high.Confidence);
    }

    [Fact]
    public async Task Churn_FlagsRegularCustomersWhoNearlyStoppedOrdering()
    {
        var h = new AiCopilotHarness();
        var lost = h.Base.AddContact(company: "Lost SA");
        var steady = h.Base.AddContact(company: "Steady SA");
        var occasional = h.Base.AddContact(company: "Occasional SA");
        foreach (var day in new[] { "2026-01-10", "2026-02-10", "2026-03-01" })
        {
            _ = h.AddInvoice(lost, "L" + day, 100m, DateOnly.Parse(day, CultureInfo.InvariantCulture));
            _ = h.AddInvoice(steady, "S" + day, 100m, DateOnly.Parse(day, CultureInfo.InvariantCulture));
        }

        _ = h.AddInvoice(lost, "L-recent", 40m, new DateOnly(2026, 5, 1));
        _ = h.AddInvoice(steady, "S-recent-1", 100m, new DateOnly(2026, 5, 1));
        _ = h.AddInvoice(steady, "S-recent-2", 100m, new DateOnly(2026, 5, 2));
        _ = h.AddInvoice(occasional, "O1", 100m, new DateOnly(2026, 1, 10));
        _ = h.AddInvoice(occasional, "O2", 100m, new DateOnly(2026, 2, 10));
        _ = h.AddInvoice(lost, "L-ancient", 999m, new DateOnly(2025, 6, 1));

        var counts = await h.Insights.GenerateAsync(null, default);

        Assert.Equal(1, counts.Churn);
        var suggestion = h.Base.Suggestions.Items.Single(s => string.Equals(s.Kind, SuggestionKinds.ChurnRisk, StringComparison.Ordinal));
        Assert.Equal("churn:" + lost.Id.ToString("D"), suggestion.SourceReference);
        Assert.Equal(0.65m, suggestion.Confidence);
        Assert.Equal(300m, suggestion.Amount);
        var payload = JsonElement.Parse(suggestion.ProposedPayloadJson);
        Assert.Equal(3, payload.GetProperty("invoices_prior_90_days").GetInt32());
        Assert.Equal(1, payload.GetProperty("invoices_last_90_days").GetInt32());
        Assert.Equal(40m, payload.GetProperty("revenue_recent").GetDecimal());
        Assert.Contains("fell from 3 to 1", suggestion.Reasoning, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Reorder_RecommendsAPurchaseForItemsAtOrBelowTheirReorderPoint()
    {
        var h = new AiCopilotHarness();
        h.Signals
            .Setup(s => s.ReorderCandidatesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new ReorderCandidate("a", "SKU-A", "Out of stock", 0m, 5m, 20m, 7),
                new ReorderCandidate("b", "SKU-B", "Low stock", 3m, 5m, 10m, 14),
                new ReorderCandidate("c", "SKU-C", "Plenty", 10m, 5m, 10m, 14),
            ]);

        var counts = await h.Insights.GenerateAsync(null, default);

        Assert.Equal(2, counts.Reorder);
        Assert.Equal(SuggestionPriorities.High, h.Base.Suggestions.Items.Single(s => string.Equals(s.SourceReference, "reorder:a", StringComparison.Ordinal)).Priority);
        var low = h.Base.Suggestions.Items.Single(s => string.Equals(s.SourceReference, "reorder:b", StringComparison.Ordinal));
        Assert.Equal(SuggestionPriorities.Normal, low.Priority);
        Assert.Equal(0.85m, low.Confidence);
        Assert.Contains("lead time is 14 days", low.Reasoning, StringComparison.Ordinal);
        Assert.Equal(0, counts.Anomalies);
    }

    [Theory]
    [InlineData("inv-001/2026", "INV0012026")]
    [InlineData(null, "")]
    public void Normalisation_KeepsLettersAndDigitsOnly(string? number, string expected)
        => Assert.Equal(expected, AnomalyGuardService.NormalizeNumber(number));

    [Fact]
    public void Iban_IsNormalisedMaskedAndReadFromTheQrBillOrTheXml()
    {
        Assert.Equal("CH9300762011623852957", AnomalyGuardService.NormalizeIban(" ch93 0076 2011 6238 5295 7 "));
        Assert.Equal(string.Empty, AnomalyGuardService.NormalizeIban(null));
        Assert.Equal("CH93" + new string('*', 13) + "2957", AnomalyGuardService.Mask("CH9300762011623852957"));
        Assert.Equal("ABAB", AnomalyGuardService.Mask("AB"));
        _ = Assert.Throws<ArgumentNullException>(() => AnomalyGuardService.Mask(null!));
        const string qr = "SPC\r\n0200\r\n1\r\n" + SwissIban + "\r\nS\r\nCreditor";
        Assert.Equal("CH9300762011623852957", AnomalyGuardService.IncomingIban(qr, null));
        Assert.Equal("IT60X0542811101000000123456", AnomalyGuardService.IncomingIban(null, "<Dati><IBAN> IT60X0542811101000000123456 </IBAN></Dati>"));
        Assert.Equal("IT60X0542811101000000123456", AnomalyGuardService.IncomingIban("not a qr bill", "<IBAN>IT60X0542811101000000123456</IBAN>"));
        Assert.Equal("IT60X0542811101000000123456", AnomalyGuardService.IncomingIban("SPC\n0200\n1\n", "<IBAN>IT60X0542811101000000123456</IBAN>"));
        Assert.Null(AnomalyGuardService.IncomingIban(null, null));
        Assert.Null(AnomalyGuardService.IncomingIban("SPC", "<Other/>"));
    }

    [Fact]
    public async Task PassiveInvoice_WithTheSameNumberOrTheSameAmountWithinAWeekIsADuplicate()
    {
        var h = new AiCopilotHarness();
        var supplier = h.AddSupplier(SwissIban);
        _ = h.AddPassive(supplier.Id, "FA-001/26", 500m, AiCopilotHarness.Today.AddDays(-40));
        var sameNumber = h.AddPassive(supplier.Id, "fa 001 26", 321m);
        var other = h.AddSupplier(null);
        _ = h.AddPassive(other.Id, "X-1", 700m, AiCopilotHarness.Today.AddDays(-3));
        var sameAmount = h.AddPassive(other.Id, "X-2", 700.005m);
        var clean = h.AddPassive(h.AddSupplier(null).Id, "Y-1", 10m);

        var byNumber = await h.Guard.ScanPassiveInvoiceAsync(sameNumber.Id, default);
        var byAmount = await h.Guard.ScanPassiveInvoiceAsync(sameAmount.Id, default);
        var none = await h.Guard.ScanPassiveInvoiceAsync(clean.Id, default);
        var missing = await h.Guard.ScanPassiveInvoiceAsync(Guid.NewGuid(), default);

        var number = Assert.Single(byNumber);
        Assert.Equal(SuggestionKinds.Anomaly, number.Kind);
        Assert.Equal(SuggestionPriorities.High, number.Priority);
        Assert.Equal(0.9m, number.Confidence);
        Assert.Equal("duplicate_invoice:" + sameNumber.Id.ToString("D"), number.SourceReference);
        var details = JsonElement.Parse(number.ProposedPayloadJson);
        Assert.Equal("high", details.GetProperty("severity").GetString());
        Assert.True(details.GetProperty("details").GetProperty("same_number").GetBoolean());
        Assert.False(details.GetProperty("details").GetProperty("same_amount_within_7_days").GetBoolean());
        var amount = JsonElement.Parse(Assert.Single(byAmount).ProposedPayloadJson).GetProperty("details");
        Assert.True(amount.GetProperty("same_amount_within_7_days").GetBoolean());
        Assert.Empty(none);
        Assert.Empty(missing);
    }

    [Fact]
    public async Task PassiveInvoice_WithAnotherPaymentIbanThanTheMasterDataIsABusinessEmailCompromise()
    {
        var h = new AiCopilotHarness();
        var supplier = h.AddSupplier(SwissIban);
        var swapped = h.AddPassive(supplier.Id, "A-1", 100m, qr: "SPC\n0200\n1\n" + OtherIban + "\nS");
        var same = h.AddPassive(supplier.Id, "A-2", 200m, qr: "SPC\n0200\n1\n" + SwissIban.Replace(" ", string.Empty, StringComparison.Ordinal) + "\nS");
        var noMaster = h.AddPassive(h.AddSupplier(null).Id, "B-1", 300m, xml: "<IBAN>" + OtherIban.Replace(" ", string.Empty, StringComparison.Ordinal) + "</IBAN>");

        var found = await h.Guard.ScanPassiveInvoiceAsync(swapped.Id, default);
        var unchanged = await h.Guard.ScanPassiveInvoiceAsync(same.Id, default);
        var withoutMaster = await h.Guard.ScanPassiveInvoiceAsync(noMaster.Id, default);

        var alert = Assert.Single(found);
        Assert.Equal(0.95m, alert.Confidence);
        Assert.Equal(SuggestionPriorities.High, alert.Priority);
        var payload = JsonElement.Parse(alert.ProposedPayloadJson);
        Assert.Equal("critical", payload.GetProperty("severity").GetString());
        Assert.Equal("CH44" + new string('*', 13) + "9012", payload.GetProperty("details").GetProperty("invoice_iban").GetString());
        Assert.DoesNotContain("CH4431999123", alert.ProposedPayloadJson, StringComparison.Ordinal);
        Assert.Empty(unchanged);
        Assert.Empty(withoutMaster);
    }

    [Fact]
    public async Task SalesInvoice_WithANonStatutoryVatRateIsFlaggedUnlessReverseChargeOrANatureApplies()
    {
        var h = new AiCopilotHarness();
        var customer = h.Base.AddContact(company: "Rossi SA");
        var bad = Sales(h, customer, "S-1", 7m, "CH");
        var reverse = Sales(h, customer, "S-2", 7m, "CH");
        reverse.SetFiscalFlags("CH", splitPayment: false, reverseCharge: true);
        var nature = Sales(h, customer, "S-3", 7m, "CH");
        nature.SetVatNature("N4");
        var statutory = Sales(h, customer, "S-4", 8.1m, "CH");

        var flagged = await h.Guard.ScanSalesInvoiceAsync(bad.Id, default);
        var viaReverse = await h.Guard.ScanSalesInvoiceAsync(reverse.Id, default);
        var viaNature = await h.Guard.ScanSalesInvoiceAsync(nature.Id, default);
        var fine = await h.Guard.ScanSalesInvoiceAsync(statutory.Id, default);

        var finding = Assert.Single(flagged);
        Assert.Equal(0.9m, finding.Confidence);
        var payload = JsonElement.Parse(finding.ProposedPayloadJson);
        Assert.Equal("vat_rate_mismatch", payload.GetProperty("rule").GetString());
        Assert.Equal("CH", payload.GetProperty("details").GetProperty("jurisdiction").GetString());
        Assert.Equal(7m, payload.GetProperty("details").GetProperty("items")[0].GetProperty("tax_rate").GetDecimal());
        Assert.Empty(viaReverse);
        Assert.Empty(viaNature);
        Assert.Empty(fine);
    }

    [Fact]
    public async Task SalesInvoice_MissingTheStatutoryFieldsOfTheElectronicInvoiceIsFlagged()
    {
        var h = new AiCopilotHarness();
        var italian = h.Base.AddContact(company: "Bianchi Srl");
        italian.ChangeCountry("IT");
        var swiss = h.Base.AddContact(company: "Rossi SA");
        var anonymous = Guid.NewGuid();
        var it = Sales(h, italian, "IT-1", 22m, "IT", withDueDate: false);
        var ch = Sales(h, swiss, "CH-1", 8.1m, "CH", withDueDate: false);
        var noContact = h.AddInvoice(new Contact(ContactTypes.Customer, "CH"), "NC-1", 10m, configure: i => i.SetFiscalFlags("CH", splitPayment: false, reverseCharge: false));
        var complete = Sales(h, swiss, "CH-2", 8.1m, "CH");

        var italianFindings = await h.Guard.ScanSalesInvoiceAsync(it.Id, default);
        var swissFindings = await h.Guard.ScanSalesInvoiceAsync(ch.Id, default);
        var orphan = await h.Guard.ScanSalesInvoiceAsync(noContact.Id, default);
        var none = await h.Guard.ScanSalesInvoiceAsync(complete.Id, default);
        var absent = await h.Guard.ScanSalesInvoiceAsync(anonymous, default);

        var it0 = JsonElement.Parse(Assert.Single(italianFindings).ProposedPayloadJson).GetProperty("details");
        Assert.Equal("SDI XML", it0.GetProperty("target").GetString());
        Assert.Equal(["due_date", "customer_vat_or_fiscal_code", "sdi_code_or_pec"], it0.GetProperty("missing").EnumerateArray().Select(e => e.GetString()));
        Assert.Equal(SuggestionPriorities.Normal, Assert.Single(italianFindings).Priority);
        var ch0 = JsonElement.Parse(Assert.Single(swissFindings).ProposedPayloadJson).GetProperty("details");
        Assert.Equal("Swiss QR-bill", ch0.GetProperty("target").GetString());
        Assert.Equal(["due_date"], ch0.GetProperty("missing").EnumerateArray().Select(e => e.GetString()));
        Assert.Contains("customer_name", JsonElement.Parse(Assert.Single(orphan).ProposedPayloadJson).GetProperty("details").GetProperty("missing").ToString(), StringComparison.Ordinal);
        Assert.Empty(none);
        Assert.Empty(absent);
    }

    [Fact]
    public async Task TenantScan_ReadsOnlyTheInvoicesOfTheLastDays()
    {
        var h = new AiCopilotHarness();
        var supplier = h.AddSupplier(SwissIban);
        _ = h.AddPassive(supplier.Id, "OLD-1", 10m, AiCopilotHarness.Today.AddDays(-60), qr: "SPC\n0200\n1\n" + OtherIban + "\nS");
        _ = h.AddPassive(supplier.Id, "NEW-1", 20m, qr: "SPC\n0200\n1\n" + OtherIban + "\nS");
        var customer = h.Base.AddContact(company: "Rossi SA");
        _ = Sales(h, customer, "S-1", 7m, "CH");
        _ = Sales(h, customer, "S-OLD", 7m, "CH", date: AiCopilotHarness.Today.AddDays(-60));

        var found = await h.Guard.ScanTenantAsync(AnomalyGuardService.DefaultScanDays, default);

        Assert.Equal(2, found.Count);
        Assert.Contains(found, s => s.SourceReference!.StartsWith("iban_change:", StringComparison.Ordinal));
        Assert.Contains(found, s => s.SourceReference!.StartsWith("vat_rate_mismatch:", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GenerateHandler_RunsTheInsightsAndTheAnomalyScanAndAuditsTheRun()
    {
        var h = new AiCopilotHarness();
        var supplier = h.AddSupplier(SwissIban);
        _ = h.AddPassive(supplier.Id, "NEW-1", 20m, qr: "SPC\n0200\n1\n" + OtherIban + "\nS");
        var handler = new GenerateInsightsCommandHandler(h.Insights, h.Guard, h.Base.Auditor, h.Base.User.Object, h.Base.UnitOfWork.Object);

        var withScan = await handler.Handle(new GenerateInsightsCommand(), default);
        var withoutScan = await handler.Handle(new GenerateInsightsCommand { WithAnomalyScan = new Optional<bool?>(false) }, default);

        Assert.Equal(1, withScan.Anomalies);
        Assert.Equal(0, withoutScan.Anomalies);
        var trail = h.Base.Trails.Added.First(t => string.Equals(t.EventType, AiAuditEvents.InsightsGenerated, StringComparison.Ordinal));
        Assert.Equal(AiAuditEvents.InsightsGenerated, trail.EventType);
        Assert.Equal(1, JsonElement.Parse(trail.PayloadJson!).GetProperty("anomalies").GetInt32());
        Assert.Equal(2, h.Base.Trails.Added.Count(t => string.Equals(t.EventType, AiAuditEvents.InsightsGenerated, StringComparison.Ordinal)));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Dashboard_ListsTheOpenRecommendationsAndAnomaliesMostUrgentFirst()
    {
        var h = new AiCopilotHarness();
        _ = h.Base.AddSuggestion(SuggestionKinds.Reorder, "{}", configure: s => s.Priority = SuggestionPriorities.Normal);
        _ = h.Base.AddSuggestion(SuggestionKinds.ChurnRisk, "{}", configure: s => s.Priority = SuggestionPriorities.High);
        _ = h.Base.AddSuggestion(SuggestionKinds.Anomaly, "{}", configure: s => s.Priority = SuggestionPriorities.Low);
        _ = h.Base.AddSuggestion(SuggestionKinds.Anomaly, "{}", configure: s => s.Priority = SuggestionPriorities.High);
        _ = h.Base.AddSuggestion(SuggestionKinds.Contact, "{}");
        _ = h.Base.AddSuggestion(SuggestionKinds.CashFlowAlert, "{}", configure: s => s.Reject(decidedBy: null, AiCognitiveHarness.Now, "closed"));
        var behaviours = Enumerable.Range(0, 12).Select(i => new PaymentBehaviour(Guid.NewGuid(), Guid.NewGuid(), "high", 3, i, 0.1m, 5, 10m)).ToList();
        var projection = new CashFlowProjection("run", "CHF", 30, ["2026-06-16"], [1m], [2m], [3m]);
        h.Signals.Setup(s => s.CashFlowAsync(30, It.IsAny<CancellationToken>())).ReturnsAsync(projection);
        h.Signals.Setup(s => s.PaymentBehavioursAsync(It.IsAny<CancellationToken>())).ReturnsAsync(behaviours);
        var handler = new GetInsightsDashboardQueryHandler(h.Signals.Object, h.Base.Suggestions, h.Base.Query, TestMapper.Create());

        var dashboard = await handler.Handle(new GetInsightsDashboardQuery("30", null, null, null), default);

        Assert.Same(projection, dashboard.CashFlow);
        Assert.Equal(GetInsightsDashboardQueryHandler.PaymentRiskCount, dashboard.PaymentRisk.Count);
        Assert.Equal([SuggestionKinds.ChurnRisk, SuggestionKinds.Reorder], dashboard.Recommendations.Select(r => r.Kind));
        Assert.Equal([SuggestionPriorities.High, SuggestionPriorities.Low], dashboard.Anomalies.Select(a => a.Priority));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Dashboard_UsesTheDefaultHorizonWhenTheQueryGivesNone()
    {
        var h = new AiCopilotHarness();
        var handler = new GetInsightsDashboardQueryHandler(h.Signals.Object, h.Base.Suggestions, h.Base.Query, TestMapper.Create());

        var dashboard = await handler.Handle(new GetInsightsDashboardQuery(null, null, null, null), default);

        Assert.Null(dashboard.CashFlow);
        Assert.Empty(dashboard.PaymentRisk);
        Assert.Empty(dashboard.Recommendations);
        Assert.Empty(dashboard.Anomalies);
        h.Signals.Verify(s => s.CashFlowAsync(null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("400", true)]
    [InlineData("0", false)]
    [InlineData("401", false)]
    [InlineData("abc", false)]
    [InlineData("-5", false)]
    [InlineData("3.5", false)]
    public void DashboardQuery_ReadsTheHorizon(string text, bool valid)
    {
        Assert.Equal(valid, GetInsightsDashboardQuery.TryParseHorizon(text, out var days));
        Assert.Equal(valid, new GetInsightsDashboardQueryValidator().Validate(new GetInsightsDashboardQuery(text, null, null, null)).IsValid);
        if (valid)
        {
            Assert.Equal(int.Parse(text, CultureInfo.InvariantCulture), days);
        }
    }

    [Fact]
    public void DashboardValidator_ChecksTheKnownFilters()
    {
        var validator = new GetInsightsDashboardQueryValidator();

        Assert.True(validator.Validate(new GetInsightsDashboardQuery(null, "pending", "reorder", "high")).IsValid);
        var invalid = validator.Validate(new GetInsightsDashboardQuery(null, "nope", "nope", "nope"));
        Assert.Equal(["kind", "priority", "status"], invalid.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    private static Invoice Sales(AiCopilotHarness h, Contact customer, string number, decimal rate, string jurisdiction, bool withDueDate = true, DateOnly? date = null)
    {
        var invoice = h.AddInvoice(customer, number, 100m, date, configure: i =>
        {
            i.SetFiscalFlags(jurisdiction, splitPayment: false, reverseCharge: false);
            if (withDueDate)
            {
                i.SetDueDate(AiCopilotHarness.Today.AddDays(30));
            }
        });
        h.InvoiceItems.Items.Add(new InvoiceItem(invoice.Id, "Service", 1m, 100m, rate));
        return invoice;
    }
}
