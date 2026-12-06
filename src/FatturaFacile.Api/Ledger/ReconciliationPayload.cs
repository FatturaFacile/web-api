// <copyright file="ReconciliationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Reconciliations;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the body of a reconciliation request (Laravel "ReconciliationController@store").
/// </summary>
public static class ReconciliationPayload
{
    /// <summary>
    /// Reads the body ("reconciliation_type", "fiscal_period_id") and validates it.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunReconciliationCommand> ReadAsync(JsonElement body, IValidator<RunReconciliationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunReconciliationCommand(
            reader.ReadString(body, "reconciliation_type").Value,
            reader.ReadString(body, "fiscal_period_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
