// <copyright file="FxRevaluationPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.FxRevaluations;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class FxRevaluationPayloadTests
{
    [Fact]
    public async Task Run_ReadsTheDateAndTheCurrency()
    {
        var command = await FxRevaluationPayload.ReadRunAsync(Json(/*lang=json,strict*/ """{ "revaluation_date": "2026-12-31", "currency": " usd " }"""), new Pass(), CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 12, 31), "usd"), (command.RevaluationDate, command.Currency));
    }

    [Fact]
    public async Task Run_AnEmptyObjectLeavesBothFieldsUnset()
    {
        var command = await FxRevaluationPayload.ReadRunAsync(Json("{}"), new Pass(), CancellationToken.None);

        Assert.Equal(new RunFxRevaluationCommand(), command);
    }

    [Fact]
    public async Task Run_ReportsTheTypeErrors()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => FxRevaluationPayload.ReadRunAsync(Json(/*lang=json,strict*/ """{ "revaluation_date": "soon", "currency": 3 }"""), new Pass(), CancellationToken.None));

        Assert.Equal(["currency", "revaluation_date"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void ReadDate_ReadsTheDateOfTheQueryStringOrNothing()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["revaluation_date"] = "2026-12-31" });

        Assert.Equal(new DateOnly(2026, 12, 31), FxRevaluationPayload.ReadDate(query));
        Assert.Null(FxRevaluationPayload.ReadDate(new QueryCollection()));
    }

    [Fact]
    public void ReadDate_ReportsAMalformedDate()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["revaluation_date"] = "31/12/2026" });

        var error = Assert.Throws<RequestValidationException>(() => FxRevaluationPayload.ReadDate(query));

        Assert.Equal("revaluation_date", Assert.Single(error.Errors).Key);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<RunFxRevaluationCommand>;
}
