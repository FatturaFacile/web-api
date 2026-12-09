// <copyright file="ProcurementOrderConfirmationApprovalPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementOrderConfirmationApprovalPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();
    private static readonly Guid Confirmation = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsThePriceFlagAndTheNotes()
    {
        var command = await OrderConfirmationApprovalPayload.Parse(Json(/*lang=json,strict*/ """{ "apply_price": true, "notes": "  Agreed " }""")).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None);

        Assert.Equal((Route, Confirmation, true, "Agreed"), (command.Id, command.ConfirmationId, command.ApplyPrice, command.Notes));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "apply_price": "1" }""", true)]
    [InlineData(/*lang=json,strict*/ """{ "apply_price": 1 }""", true)]
    [InlineData(/*lang=json,strict*/ """{ "apply_price": "0" }""", false)]
    [InlineData(/*lang=json,strict*/ """{ "apply_price": false }""", false)]
    [InlineData(/*lang=json,strict*/ """{ "apply_price": null }""", false)]
    [InlineData(/*lang=json,strict*/ """{ "apply_price": "" }""", false)]
    [InlineData("{}", false)]
    public async Task Parse_ReadsTheBooleanForms(string json, bool expected)
    {
        var command = await OrderConfirmationApprovalPayload.Parse(Json(json)).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None);

        Assert.Equal(expected, command.ApplyPrice);
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await OrderConfirmationApprovalPayload.Parse(default).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None);

        Assert.False(command.ApplyPrice);
        Assert.Null(command.Notes);
    }

    [Fact]
    public async Task Parse_ABodyThatIsNotAnObjectHasNoFields()
    {
        var command = await OrderConfirmationApprovalPayload.Parse(Json("[1]")).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None);

        Assert.False(command.ApplyPrice);
        Assert.Null(command.Notes);
    }

    [Fact]
    public async Task Parse_BlankNotesAreNull()
    {
        var command = await OrderConfirmationApprovalPayload.Parse(Json(/*lang=json,strict*/ """{ "notes": "   " }""")).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Notes);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => OrderConfirmationApprovalPayload.Parse(Json(/*lang=json,strict*/ """{ "apply_price": "maybe", "notes": [] }""")).EnsureAsync(Route, Confirmation, new PassThrough(), CancellationToken.None));

        Assert.Equal(["apply_price", "notes"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<ApproveOrderConfirmationCommand>;
}
