// <copyright file="FinancePayloadBranchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Api.FxHedging;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Sdi;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.FxHedging.AccountMappings;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.Sales.Tax;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Application.Treasury.Statements;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class FinancePayloadBranchTests
{
    [Fact]
    public async Task TransferPricing_TellsAbsentNullAndSentApart()
    {
        var absent = await TransferPricingPayload.AgreementAsync(id: null, Json("{}"), new AcceptAllValidator<SaveAgreementCommand>(), CancellationToken.None);
        var empty = await TransferPricingPayload.AgreementAsync(
            id: null,
            Json(/*lang=json,strict*/ """{ "driver_certified_values": null, "classification_rules": null }"""),
            new AcceptAllValidator<SaveAgreementCommand>(),
            CancellationToken.None);
        var sent = await TransferPricingPayload.AgreementAsync(
            id: null,
            Json(/*lang=json,strict*/ """
                {
                  "driver_certified_values": { "value": 5, "certified_at": "2031-02-03" },
                  "classification_rules": [ { "match": { "cost_center": "a" }, "classification": "c" }, {} ]
                }
                """),
            new AcceptAllValidator<SaveAgreementCommand>(),
            CancellationToken.None);

        Assert.False(absent.DriverCertifiedValues.HasValue);
        Assert.False(absent.ClassificationRules.HasValue);
        Assert.True(empty.DriverCertifiedValues.HasValue);
        Assert.Null(empty.DriverCertifiedValues.Value);
        Assert.True(empty.ClassificationRules.HasValue);
        Assert.Null(empty.ClassificationRules.Value);
        Assert.Equal((5m, "2031-02-03"), (sent.DriverCertifiedValues.Value!.Value, sent.DriverCertifiedValues.Value.CertifiedAt));
        Assert.Equal(["c", string.Empty], sent.ClassificationRules.Value!.Select(r => r.Classification));
    }

    [Fact]
    public async Task TransferPricing_ReadsTheBenefitChecklistWhenSent()
    {
        var validator = new AcceptAllValidator<RecordBenefitTestCommand>();

        var without = await TransferPricingPayload.BenefitTestAsync(Guid.NewGuid(), Json("{}"), validator, CancellationToken.None);
        var with = await TransferPricingPayload.BenefitTestAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "checklist": [ { "key": "k", "checked": true } ] }"""), validator, CancellationToken.None);

        Assert.Null(without.Checklist);
        Assert.Equal("k", Assert.Single(with.Checklist!).Key);
    }

    [Fact]
    public async Task CsvProfile_ReadsEveryKindOfColumnText()
    {
        var validator = new AcceptAllValidator<CreateCsvProfileCommand>();

        var command = await TreasuryPayload.CreateCsvProfileAsync(
            Json(/*lang=json,strict*/ """{ "columns": { "a": null, "b": "x", "c": 2, "d": true, "e": false, "f": {}, "g": [] } }"""),
            validator,
            CancellationToken.None);
        var none = await TreasuryPayload.CreateCsvProfileAsync(Json(/*lang=json,strict*/ """{ "columns": null }"""), validator, CancellationToken.None);

        Assert.Equal([null, "x", "2", "true", "false", "{}", "[]"], command.Columns.Value!.OrderBy(c => c.Key, StringComparer.Ordinal).Select(c => c.Value));
        Assert.False(none.Columns.HasValue);
    }

    [Fact]
    public async Task FxHedging_ReadsRateRulesAndMappings()
    {
        var pools = new AcceptAllValidator<CreateCashPoolCommand>();
        var mappings = new AcceptAllValidator<SaveAccountMappingsCommand>();

        var absent = await FxHedgingPayload.PoolAsync(Json("{}"), pools, CancellationToken.None);
        var mixed = await FxHedgingPayload.PoolAsync(
            Json(/*lang=json,strict*/ """{ "intercompany_lending_rate_rule": null, "intercompany_borrowing_rate_rule": [] }"""),
            pools,
            CancellationToken.None);
        var sent = await FxHedgingPayload.PoolAsync(
            Json(/*lang=json,strict*/ """{ "intercompany_lending_rate_rule": { "reference_rate": "saron", "spread_bps": 5 } }"""),
            pools,
            CancellationToken.None);
        var noRows = await FxHedgingPayload.MappingsAsync(Json("{}"), mappings, CancellationToken.None);
        var nullRows = await FxHedgingPayload.MappingsAsync(Json(/*lang=json,strict*/ """{ "mappings": null }"""), mappings, CancellationToken.None);
        var rows = await FxHedgingPayload.MappingsAsync(Json(/*lang=json,strict*/ """{ "mappings": [ { "role": "r" } ] }"""), mappings, CancellationToken.None);

        Assert.False(absent.IntercompanyLendingRateRule.HasValue);
        Assert.True(mixed.IntercompanyLendingRateRule.HasValue);
        Assert.Null(mixed.IntercompanyLendingRateRule.Value);
        Assert.NotNull(mixed.IntercompanyBorrowingRateRule.Value);
        Assert.Equal("saron", sent.IntercompanyLendingRateRule.Value!.ReferenceRate.Value);
        Assert.False(noRows.Mappings.HasValue);
        Assert.Null(nullRows.Mappings.Value);
        Assert.Single(rows.Mappings.Value!);
    }

    [Fact]
    public void FxHedging_ReadsTheReportParameters()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["as_of"] = string.Empty,
            ["horizon_months"] = "3",
            ["currencies"] = "EUR",
            ["currencies[0]"] = "USD",
            ["shocks[eur]"] = "5",
            ["shocks[]"] = "6",
            ["other"] = "x",
        });

        var exposure = FxHedgingPayload.ExposureQuery(query);
        var sensitivity = FxHedgingPayload.SensitivityQuery(query);

        Assert.Equal((null, "3"), (exposure.AsOf, exposure.HorizonMonths));
        Assert.Equal(["EUR", "USD"], exposure.Currencies.Order(StringComparer.Ordinal));
        Assert.Equal("EUR", Assert.Single(sensitivity.Shocks).Key);
    }

    [Theory]
    [InlineData("""{}""", false, false, false)]
    [InlineData("""{ "fund": {}, "enasarco": [] }""", false, false, false)]
    [InlineData("""{ "fund": { "x": 1 }, "enasarco": { "x": 1 } }""", true, false, true)]
    [InlineData("""{ "fund": [1], "enasarco": { "rate": 1 } }""", true, true, true)]
    [InlineData("""{ "fund": null, "enasarco": null }""", true, true, false)]
    public async Task FiscalPreview_ValidatesOnlyTheOptionsThatWereSent(string body, bool fund, bool enasarco, bool contactRequired)
    {
        var query = await FiscalPreviewPayload.ReadAsync(Json(body), new AcceptAllValidator<PreviewItalianFiscalQuery>(), CancellationToken.None);

        Assert.Equal((fund, enasarco, contactRequired), (query.Fund.HasValue, query.Enasarco.HasValue, query.ContactRequired));
        Assert.False(query.Withholding.HasValue);
    }

    [Fact]
    public async Task SdiConfiguration_ReadsAJsonBodyWithoutACertificate()
    {
        var read = await SdiConfigurationPayload.ReadAsync(Body(/*lang=json,strict*/ """{ "channel_type": "pec", "certificate": null }"""), CancellationToken.None);
        var nothing = Body("ignored");
        nothing.ContentLength = 0;
        var bare = await SdiConfigurationPayload.ReadAsync(nothing, CancellationToken.None);

        Assert.Equal("pec", read.Command.ChannelType.Value);
        Assert.False(bare.Command.ChannelType.HasValue);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => SdiConfigurationPayload.ReadAsync(Body(/*lang=json,strict*/ """{ "certificate": "x" }"""), CancellationToken.None));
        _ = await Assert.ThrowsAsync<BadHttpRequestException>(() => SdiConfigurationPayload.ReadAsync(Body("{"), CancellationToken.None));
    }

    [Fact]
    public async Task SdiConfiguration_ReadsTheCertificateOfAForm()
    {
        var sent = await SdiConfigurationPayload.ReadAsync(Form(certificateLength: 3), CancellationToken.None);
        var none = await SdiConfigurationPayload.ReadAsync(Form(certificateLength: null), CancellationToken.None);

        Assert.Equal(3, sent.Command.Certificate!.Value.Length);
        Assert.Null(none.Command.Certificate);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => SdiConfigurationPayload.ReadAsync(Form(certificateLength: (512 * 1024) + 1), CancellationToken.None));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => SdiConfigurationPayload.ReadAsync(Form(certificateLength: null, ("certificate", "x")), CancellationToken.None));
    }

    private static HttpRequest Body(string json)
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = "application/json";
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));
        return context.Request;
    }

    private static HttpRequest Form(int? certificateLength, params (string Key, string Value)[] fields)
    {
        var context = new DefaultHttpContext();
        var files = new FormFileCollection();
        if (certificateLength is { } length)
        {
            files.Add(new FormFile(new MemoryStream(new byte[length]), 0, length, "certificate", "c.p12"));
        }

        context.Request.ContentType = "multipart/form-data; boundary=x";
        context.Request.Form = new FormCollection(fields.ToDictionary(f => f.Key, f => new StringValues(f.Value), StringComparer.Ordinal), files);
        return context.Request;
    }
}
