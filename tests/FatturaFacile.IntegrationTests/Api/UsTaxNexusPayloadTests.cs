// <copyright file="UsTaxNexusPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class UsTaxNexusPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryFieldAndTheId()
    {
        var id = Guid.NewGuid();
        var payload = UsTaxNexusPayload.Parse(Json(/*lang=json,strict*/ """{ "state": "TX", "nexus_type": "economic", "established_on": "2026-01-01", "ended_on": "2026-06-30", "registration_number": "R-1", "sales_threshold": 100000.5, "transactions_threshold": 200 }"""));

        var command = await payload.ToCommandAsync(id, new Pass(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal(("TX", "economic", new DateOnly(2026, 1, 1), new DateOnly(2026, 6, 30), "R-1", 100000.5m, 200), (command.State.Value, command.NexusType.Value, command.EstablishedOn.Value, command.EndedOn.Value, command.RegistrationNumber.Value, command.SalesThreshold.Value, command.TransactionsThreshold.Value));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await UsTaxNexusPayload.Parse(Json("{}")).ToCommandAsync(id: null, new Pass(), CancellationToken.None);

        Assert.Equal(new SaveUsTaxNexusCommand(), command);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            UsTaxNexusPayload.Parse(Json(/*lang=json,strict*/ """{ "state": 1, "nexus_type": 2, "established_on": "x", "ended_on": "y", "registration_number": 3, "sales_threshold": "z", "transactions_threshold": "w" }""")).ToCommandAsync(id: null, new Pass(), CancellationToken.None));

        Assert.Equal(["ended_on", "established_on", "nexus_type", "registration_number", "sales_threshold", "state", "transactions_threshold"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveUsTaxNexusCommand>;
}
