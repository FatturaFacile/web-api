// <copyright file="SaveEnasarcoParameterPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Enasarco;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class SaveEnasarcoParameterPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var payload = SaveEnasarcoParameterPayload.Parse(Json(/*lang=json,strict*/ """{ "year": 2026, "agent_type": "single_mandate", "rate_percent": 17.5, "agent_share_percent": 50, "annual_ceiling": 40000, "minimum_contribution": 400, "source": "Circular" }"""));

        var command = await payload.ToCommandAsync(new Pass(), CancellationToken.None);

        Assert.Equal((2026, "single_mandate", 17.5m, 50m, 40000m, 400m, "Circular"), (command.Year, command.AgentType, command.RatePercent, command.AgentSharePercent, command.AnnualCeiling, command.MinimumContribution, command.Source));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await SaveEnasarcoParameterPayload.Parse(Json("{}")).ToCommandAsync(new Pass(), CancellationToken.None);

        Assert.Equal(new SaveEnasarcoParameterCommand(), command);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            SaveEnasarcoParameterPayload.Parse(Json(/*lang=json,strict*/ """{ "year": "x", "agent_type": 1, "rate_percent": "a", "agent_share_percent": "b", "annual_ceiling": "c", "minimum_contribution": "d", "source": 2 }""")).ToCommandAsync(new Pass(), CancellationToken.None));

        Assert.Equal(["agent_share_percent", "agent_type", "annual_ceiling", "minimum_contribution", "rate_percent", "source", "year"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveEnasarcoParameterCommand>;
}
