// <copyright file="LedgerDimensionPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Dimensions;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class LedgerDimensionPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryFieldAndTheKind()
    {
        var id = Guid.NewGuid();

        var command = await LedgerDimensionPayload.Parse(Json(/*lang=json,strict*/ """{ "code": " CC-1 ", "name": "Marketing", "is_active": false }"""), DimensionKind.ProfitCenter)
            .EnsureTypesAsync(id, new Pass(), CancellationToken.None);

        Assert.Equal((DimensionKind.ProfitCenter, id), (command.Kind, command.Id));
        Assert.Equal(("CC-1", "Marketing", false), (command.Code.Value, command.Name.Value, command.IsActive.Value));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnsetAndCreates()
    {
        var command = await LedgerDimensionPayload.Parse(Json("{}"), DimensionKind.CostCenter).EnsureTypesAsync(id: null, new Pass(), CancellationToken.None);

        Assert.Null(command.Id);
        Assert.False(command.Code.HasValue);
        Assert.False(command.Name.HasValue);
        Assert.False(command.IsActive.HasValue);
    }

    [Fact]
    public async Task Parse_KeepsAnExplicitNull()
    {
        var command = await LedgerDimensionPayload.Parse(Json(/*lang=json,strict*/ """{ "code": null, "is_active": null }"""), DimensionKind.CostCenter).EnsureTypesAsync(id: null, new Pass(), CancellationToken.None);

        Assert.True(command.Code.HasValue);
        Assert.Null(command.Code.Value);
        Assert.True(command.IsActive.HasValue);
        Assert.Null(command.IsActive.Value);
    }

    [Fact]
    public async Task Parse_ReportsEveryTypeErrorAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            LedgerDimensionPayload.Parse(Json(/*lang=json,strict*/ """{ "code": 5, "name": [], "is_active": "maybe" }"""), DimensionKind.CostCenter).EnsureTypesAsync(id: null, new Pass(), CancellationToken.None));

        Assert.Equal(["code", "is_active", "name"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveDimensionCommand>;
}
