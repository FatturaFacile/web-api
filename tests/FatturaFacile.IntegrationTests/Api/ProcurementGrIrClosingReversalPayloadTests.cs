// <copyright file="ProcurementGrIrClosingReversalPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementGrIrClosingReversalPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsTheReasonAndTheReversalDate()
    {
        var command = await GrIrClosingReversalPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": " Invoice arrived ", "reversal_date": "2026-12-01" }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal((Route, "Invoice arrived", new DateOnly(2026, 12, 1)), (command.Id, command.Reason, command.ReversalDate));
    }

    [Fact]
    public async Task Parse_ARequestWithoutABodyHasNoFields()
    {
        var command = await GrIrClosingReversalPayload.Parse(null).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Reason);
        Assert.Null(command.ReversalDate);
    }

    [Fact]
    public async Task Parse_AnEmptyObjectHasNoFields()
    {
        var command = await GrIrClosingReversalPayload.Parse(Json("{}")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Reason);
        Assert.Null(command.ReversalDate);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => GrIrClosingReversalPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": 5, "reversal_date": "tomorrow" }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["reason", "reversal_date"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<ReverseGrIrClosingCommand>;
}
