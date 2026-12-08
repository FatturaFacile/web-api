// <copyright file="SwissFiscalErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// The rule violations of the Swiss fiscal documents (422).
/// </summary>
public static class SwissFiscalErrors
{
    /// <summary>The problem code.</summary>
    public const string Code = "swiss_fiscal_rule_violation";

    /// <summary>
    /// A fiscal document rule is violated. The reason is also the "reason" parameter of the translated problem detail.
    /// </summary>
    /// <param name="message">The reason.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Violation(string message) =>
        new(Code, message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = message });

    /// <summary>
    /// The QR-bill fields do not form a slip a bank would accept.
    /// </summary>
    /// <param name="reason">The reason.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException InvalidQrBill(string reason) => Violation("Invalid QR-bill: " + reason);
}
