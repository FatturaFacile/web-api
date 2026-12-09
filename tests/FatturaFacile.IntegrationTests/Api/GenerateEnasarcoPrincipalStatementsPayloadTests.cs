// <copyright file="GenerateEnasarcoPrincipalStatementsPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Enasarco;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class GenerateEnasarcoPrincipalStatementsPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var payload = GenerateEnasarcoPrincipalStatementsPayload.Parse(Json(/*lang=json,strict*/ """{ "year": 2026, "quarter": 2, "agent_type": "single_mandate", "agent_types": ["single_mandate", "multi_mandate"] }"""));

        var command = await payload.ToCommandAsync(new Pass(), CancellationToken.None);

        Assert.Equal((2026, 2, "single_mandate"), (command.Year, command.Quarter, command.AgentType));
        Assert.Equal(["single_mandate", "multi_mandate"], command.AgentTypes!);
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await GenerateEnasarcoPrincipalStatementsPayload.Parse(Json("{}")).ToCommandAsync(new Pass(), CancellationToken.None);

        Assert.Equal(new GenerateEnasarcoPrincipalStatementsCommand(), command);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            GenerateEnasarcoPrincipalStatementsPayload.Parse(Json(/*lang=json,strict*/ """{ "year": "x", "quarter": "y", "agent_type": 1, "agent_types": "z" }""")).ToCommandAsync(new Pass(), CancellationToken.None));

        Assert.Equal(["agent_type", "agent_types", "quarter", "year"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<GenerateEnasarcoPrincipalStatementsCommand>;
}
