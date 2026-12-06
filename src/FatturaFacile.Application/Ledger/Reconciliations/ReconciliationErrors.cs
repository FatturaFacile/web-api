// <copyright file="ReconciliationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// The errors of the reconciliations.
/// </summary>
public static class ReconciliationErrors
{
    /// <summary>
    /// The code of the 404 of a missing reconciliation run.
    /// </summary>
    public const string ReconciliationNotFound = "ledger_reconciliation_not_found";

    /// <summary>
    /// The field the period is reported under.
    /// </summary>
    public const string PeriodField = "fiscal_period_id";

    /// <summary>
    /// Builds the error of a run that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(ReconciliationNotFound, "The reconciliation does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a period that does not exist.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException PeriodMissing() =>
        RequestValidationException.ForField(PeriodField, "The selected fiscal period id is invalid.");

    /// <summary>
    /// Builds the error of a control account that does not exist.
    /// </summary>
    /// <param name="type">The type of the reconciliation.</param>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException AccountMissing(string type) =>
        new(ReconciliationNotFound, "No control account is configured for the " + type + " reconciliation.", parameters: null);
}
