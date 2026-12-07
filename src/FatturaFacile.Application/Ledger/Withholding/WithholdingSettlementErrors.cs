// <copyright file="WithholdingSettlementErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// The refusals of the withholding settlements, with the codes the translations use.
/// </summary>
public static class WithholdingSettlementErrors
{
    /// <summary>
    /// The code of a settlement that does not exist.
    /// </summary>
    public const string SettlementNotFound = "ledger_withholding_settlement_not_found";

    /// <summary>
    /// The code of a settlement that is not in the calculated status.
    /// </summary>
    public const string NotCalculated = "ledger_withholding_settlement_not_calculated";

    /// <summary>
    /// Creates the refusal of a settlement that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(SettlementNotFound, "The withholding settlement does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of a settlement that cannot be paid because it is not waiting for the payment.
    /// </summary>
    /// <param name="status">The status of the settlement.</param>
    /// <returns>The exception (409).</returns>
    public static ConflictException NotCalculatedYet(string status) =>
        new(NotCalculated, $"Only a calculated withholding settlement can be paid; this one is [{status}].", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>
    /// Creates a validation refusal on a field.
    /// </summary>
    /// <param name="field">The field of the request.</param>
    /// <param name="message">The reason.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException Refuse(string field, string message) => RequestValidationException.ForField(field, message);
}
