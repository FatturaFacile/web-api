// <copyright file="ProcurementPurchaseOrderDispatchPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementPurchaseOrderDispatchPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsTheChannelAndTheRecipient()
    {
        var command = await PurchaseOrderDispatchPayload.Parse(Json(/*lang=json,strict*/ """{ "channel": " email ", "recipient": "  buyer@supplier.test " }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal((Route, "email", "buyer@supplier.test"), (command.Id, command.Input.Channel, command.Input.Recipient));
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await PurchaseOrderDispatchPayload.Parse(default).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.Channel);
        Assert.Null(command.Input.Recipient);
    }

    [Fact]
    public async Task Parse_ABodyThatIsNotAnObjectHasNoFields()
    {
        var command = await PurchaseOrderDispatchPayload.Parse(Json("[1]")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.Channel);
        Assert.Null(command.Input.Recipient);
    }

    [Fact]
    public async Task Parse_ExplicitNullsAndBlankTextAreNull()
    {
        var command = await PurchaseOrderDispatchPayload.Parse(Json(/*lang=json,strict*/ """{ "channel": null, "recipient": "   " }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.Channel);
        Assert.Null(command.Input.Recipient);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseOrderDispatchPayload.Parse(Json(/*lang=json,strict*/ """{ "channel": 5, "recipient": [] }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["channel", "recipient"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<DispatchProcurementOrderCommand>;
}
