// <copyright file="UsTaxJurisdictionPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class UsTaxJurisdictionPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryFieldAndTheId()
    {
        var id = Guid.NewGuid();
        var payload = UsTaxJurisdictionPayload.Parse(Json(/*lang=json,strict*/ """{ "code": "US-CA-LA", "name": "Los Angeles", "state": "CA", "level": "county", "county": "Los Angeles", "city": "LA", "zip_prefix": "900", "is_active": false }"""));

        var command = await payload.ToCommandAsync(id, new Pass(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal(("US-CA-LA", "Los Angeles", "CA", "county", "Los Angeles", "LA", "900", false), (command.Code.Value, command.Name.Value, command.State.Value, command.Level.Value, command.County.Value, command.City.Value, command.ZipPrefix.Value, command.IsActive.Value));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await UsTaxJurisdictionPayload.Parse(Json("{}")).ToCommandAsync(id: null, new Pass(), CancellationToken.None);

        Assert.Equal(new SaveUsTaxJurisdictionCommand(), command);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            UsTaxJurisdictionPayload.Parse(Json(/*lang=json,strict*/ """{ "code": 1, "name": 2, "state": 3, "level": 4, "county": 5, "city": 6, "zip_prefix": 7, "is_active": "x" }""")).ToCommandAsync(id: null, new Pass(), CancellationToken.None));

        Assert.Equal(["city", "code", "county", "is_active", "level", "name", "state", "zip_prefix"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveUsTaxJurisdictionCommand>;
}
