// <copyright file="ReconciliationPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Reconciliations;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ReconciliationPayloadTests
{
    [Fact]
    public async Task Read_ReadsTheTypeAndThePeriod()
    {
        var period = Guid.NewGuid().ToString("D");

        var command = await ReconciliationPayload.ReadAsync(Json($$"""{ "reconciliation_type": " subledger_ar ", "fiscal_period_id": "{{period}}" }"""), new Pass(), CancellationToken.None);

        Assert.Equal(new RunReconciliationCommand("subledger_ar", period), command);
    }

    [Fact]
    public async Task Read_AnEmptyObjectLeavesBothFieldsUnset()
    {
        var command = await ReconciliationPayload.ReadAsync(Json("{}"), new Pass(), CancellationToken.None);

        Assert.Equal(new RunReconciliationCommand(null, null), command);
    }

    [Fact]
    public async Task Read_ReportsFieldsThatAreNotText()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ReconciliationPayload.ReadAsync(Json(/*lang=json,strict*/ """{ "reconciliation_type": 1, "fiscal_period_id": [] }"""), new Pass(), CancellationToken.None));

        Assert.Equal(["fiscal_period_id", "reconciliation_type"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<RunReconciliationCommand>;
}
