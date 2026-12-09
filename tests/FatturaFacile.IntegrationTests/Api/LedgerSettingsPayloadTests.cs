// <copyright file="LedgerSettingsPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Settings;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class LedgerSettingsPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var account = Guid.NewGuid();
        var provision = Guid.NewGuid();
        var payload = LedgerSettingsPayload.Parse(Json($$"""{ "posting_accounts": { "receivables": "{{account}}", "payables": null }, "manual_journal_approval_required": true, "manual_journal_approval_threshold": 500.5, "fx_unrealised_gain_provision_account_id": "{{provision}}", "enforce_swiss_imparity_principle": false, "unrealised_gain_treatment": "recognise" }"""));

        var command = await payload.EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.Equal(account, command.PostingAccounts.Value!["receivables"]);
        Assert.Null(command.PostingAccounts.Value["payables"]);
        Assert.False(command.HasUnknownPostingRoles);
        Assert.Equal((true, 500.5m, provision, false, "recognise"), (command.ManualJournalApprovalRequired.Value, command.ManualJournalApprovalThreshold.Value, command.FxUnrealisedGainProvisionAccountId.Value, command.EnforceSwissImparityPrinciple.Value, command.UnrealisedGainTreatment.Value));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await LedgerSettingsPayload.Parse(Json("{}")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.False(command.PostingAccounts.HasValue);
        Assert.False(command.HasUnknownPostingRoles);
        Assert.False(command.ManualJournalApprovalRequired.HasValue);
        Assert.False(command.UnrealisedGainTreatment.HasValue);
    }

    [Fact]
    public async Task Parse_ANullPostingAccountsFieldIsKept()
    {
        var command = await LedgerSettingsPayload.Parse(Json(/*lang=json,strict*/ """{ "posting_accounts": null }""")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.True(command.PostingAccounts.HasValue);
        Assert.Null(command.PostingAccounts.Value);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "posting_accounts": { "unknown_role": null } }""")]
    [InlineData(/*lang=json,strict*/ """{ "posting_accounts": [ 1 ] }""")]
    public async Task Parse_FlagsUnknownPostingRoles(string json)
    {
        var command = await LedgerSettingsPayload.Parse(Json(json)).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.True(command.HasUnknownPostingRoles);
    }

    [Fact]
    public async Task Parse_AnEmptyListOfPostingAccountsIsNotUnknown()
    {
        var command = await LedgerSettingsPayload.Parse(Json(/*lang=json,strict*/ """{ "posting_accounts": [] }""")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.False(command.HasUnknownPostingRoles);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            LedgerSettingsPayload.Parse(Json(/*lang=json,strict*/ """{ "posting_accounts": { "receivables": "nope" }, "manual_journal_approval_required": "x", "manual_journal_approval_threshold": "y", "fx_unrealised_gain_provision_account_id": "z", "unrealised_gain_treatment": 1 }""")).EnsureTypesAsync(new Pass(), CancellationToken.None));

        Assert.Equal(
            ["fx_unrealised_gain_provision_account_id", "manual_journal_approval_required", "manual_journal_approval_threshold", "posting_accounts.receivables", "unrealised_gain_treatment"],
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<UpdateLedgerSettingsCommand>;
}
