// <copyright file="AccountingTemplateRunPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.AccountingTemplates;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class AccountingTemplateRunPayloadTests
{
    [Fact]
    public async Task ForPreview_ReadsTheAmountTheRateTheAccountsAndTheCostCenter()
    {
        var id = Guid.NewGuid();
        var costCenter = Guid.NewGuid();
        var payload = AccountingTemplateRunPayload.ForPreview(Json($$"""{ "amount": 12.5, "tax_rate": 7.7, "cost_center_id": "{{costCenter}}", "accounts": { "a": "1000", "b": "x" } }"""));

        var query = await payload.ToPreviewAsync(id, new PassPreview(), CancellationToken.None);

        Assert.Equal(id, query.Id);
        Assert.Equal((12.5m, 7.7m, costCenter), (query.Amount, query.TaxRate, query.CostCenterId));
        Assert.Equal("1000", query.Accounts!["a"]);
    }

    [Fact]
    public async Task ForPreview_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            AccountingTemplateRunPayload.ForPreview(Json(/*lang=json,strict*/ """{ "amount": "x", "tax_rate": true, "cost_center_id": "nope", "accounts": 5 }""")).ToPreviewAsync(Guid.NewGuid(), new PassPreview(), CancellationToken.None));

        Assert.Equal(["accounts", "amount", "cost_center_id", "tax_rate"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task ForPosting_ReadsTheJournalFieldsToo()
    {
        var period = Guid.NewGuid();
        var payload = AccountingTemplateRunPayload.ForPosting(Json($$"""{ "amount": 1, "posting_date": "2026-03-31", "description": "d", "status": "posted", "fiscal_period_id": "{{period}}", "post_to_ledgers": ["01", "tax"] }"""));

        var command = await payload.ToPostAsync(Guid.NewGuid(), "de", new PassPost(), CancellationToken.None);

        Assert.Equal("de", command.Locale);
        Assert.Equal(new DateOnly(2026, 3, 31), command.PostingDate);
        Assert.Equal(("d", "posted", period), (command.Description, command.Status, command.FiscalPeriodId));
        Assert.Equal(["01", "tax"], command.PostToLedgers);
    }

    [Fact]
    public async Task ForPosting_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            AccountingTemplateRunPayload.ForPosting(Json(/*lang=json,strict*/ """{ "posting_date": "no", "description": 1, "status": 2, "fiscal_period_id": "no", "post_to_ledgers": "01" }""")).ToPostAsync(Guid.NewGuid(), "en", new PassPost(), CancellationToken.None));

        Assert.Contains("posting_date", error.Errors.Keys);
        Assert.Contains("fiscal_period_id", error.Errors.Keys);
        Assert.Contains("post_to_ledgers", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassPreview : AbstractValidator<PreviewAccountingTemplateQuery>;

    private sealed class PassPost : AbstractValidator<PostAccountingTemplateCommand>;
}
