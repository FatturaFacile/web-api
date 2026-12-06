// <copyright file="PayrollWageCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// The wage type codes that are due to the tax authorities and to the social insurers (Laravel "PayrollLedgerService" TAX_CODES and
/// SOCIAL_CODES).
/// </summary>
public static class PayrollWageCodes
{
    /// <summary>
    /// Gets the employee deductions due to the tax authorities: Swiss withholding tax, IRPEF and its surcharges.
    /// </summary>
    public static IReadOnlyList<string> Tax { get; } = ["9050", "IT6000", "IT6100", "IT6200"];

    /// <summary>
    /// Gets the employee and employer contributions due to social insurers.
    /// </summary>
    public static IReadOnlyList<string> Social { get; } =
        ["9000", "9010", "9020", "9030", "9040", "9500", "9505", "9510", "9520", "9530", "9540", "9550", "IT5000", "IT8000"];

    /// <summary>
    /// Tells whether a code is a tax code.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> for a tax code.</returns>
    public static bool IsTax(string code) => Tax.Contains(code, StringComparer.Ordinal);

    /// <summary>
    /// Tells whether a code is a social contribution code.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> for a social contribution code.</returns>
    public static bool IsSocial(string code) => Social.Contains(code, StringComparer.Ordinal);
}
