// <copyright file="ProcurementPurchaseOrderDecisionPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementPurchaseOrderDecisionPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Approve_ReadsTheReasonTheNotesAndTheDelegate()
    {
        var delegateTo = Guid.NewGuid();
        var body = Json($$"""{ "reason": "  Within budget ", "notes": "Checked", "delegate_to_user_id": "{{delegateTo}}" }""");

        var command = await PurchaseOrderDecisionPayload.Parse(body).EnsureAsync(Route, approve: true, new PassThrough(), CancellationToken.None);

        Assert.Equal((Route, true, "Within budget", "Checked", delegateTo), (command.Id, command.Approve, command.Input.Reason.Value, command.Input.Notes.Value, command.Input.DelegateToUserId.Value));
    }

    [Fact]
    public async Task Reject_CarriesTheRejectDecision()
    {
        var command = await PurchaseOrderDecisionPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": "Too expensive" }""")).EnsureAsync(Route, approve: false, new PassThrough(), CancellationToken.None);

        Assert.Equal((Route, false, "Too expensive"), (command.Id, command.Approve, command.Input.Reason.Value));
    }

    [Fact]
    public async Task AnAbsentBodyHasNoFields()
    {
        var command = await PurchaseOrderDecisionPayload.Parse(default).EnsureAsync(Route, approve: true, new PassThrough(), CancellationToken.None);

        Assert.False(command.Input.Reason.HasValue);
        Assert.False(command.Input.Notes.HasValue);
        Assert.False(command.Input.DelegateToUserId.HasValue);
    }

    [Fact]
    public async Task ABodyThatIsNotAnObjectHasNoFields()
    {
        var command = await PurchaseOrderDecisionPayload.Parse(Json("[1]")).EnsureAsync(Route, approve: true, new PassThrough(), CancellationToken.None);

        Assert.False(command.Input.Reason.HasValue);
    }

    [Fact]
    public async Task ExplicitNullsAndBlankTextAreNullValuesThatArePresent()
    {
        var command = await PurchaseOrderDecisionPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": null, "notes": "   ", "delegate_to_user_id": "" }""")).EnsureAsync(Route, approve: true, new PassThrough(), CancellationToken.None);

        Assert.True(command.Input.Reason.HasValue);
        Assert.Null(command.Input.Reason.Value);
        Assert.True(command.Input.Notes.HasValue);
        Assert.Null(command.Input.Notes.Value);
        Assert.True(command.Input.DelegateToUserId.HasValue);
        Assert.Null(command.Input.DelegateToUserId.Value);
    }

    [Fact]
    public async Task TheTypeErrorsAreReportedByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseOrderDecisionPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": 1, "notes": [], "delegate_to_user_id": "x" }""")).EnsureAsync(Route, approve: true, new PassThrough(), CancellationToken.None));

        Assert.Equal(["delegate_to_user_id", "notes", "reason"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<DecideProcurementOrderCommand>;
}
