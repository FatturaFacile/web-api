// <copyright file="ProcurementOrderConfirmationRejectionPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementOrderConfirmationRejectionPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();
    private static readonly Guid Confirmation = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsTheTrimmedReason()
    {
        var command = await OrderConfirmationRejectionPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": "  Prices too high " }""")).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None);

        Assert.Equal((Route, Confirmation, "Prices too high"), (command.Id, command.ConfirmationId, command.Reason));
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoReason()
    {
        var command = await OrderConfirmationRejectionPayload.Parse(default).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Reason);
    }

    [Fact]
    public async Task Parse_ABodyThatIsNotAnObjectHasNoReason()
    {
        var command = await OrderConfirmationRejectionPayload.Parse(Json("[1]")).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Reason);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "reason": null }""")]
    [InlineData(/*lang=json,strict*/ """{ "reason": "   " }""")]
    public async Task Parse_ANullOrBlankReasonIsNull(string json)
    {
        var command = await OrderConfirmationRejectionPayload.Parse(Json(json)).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Reason);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorOfTheReason()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => OrderConfirmationRejectionPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": 5 }""")).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None));

        Assert.Equal(["reason"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<RejectOrderConfirmationCommand>;
}
