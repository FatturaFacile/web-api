// <copyright file="PayrollProfileFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Presents the figures of a payroll profile.</summary>
public static class PayrollProfileFigures
{
    /// <summary>The warning given when the check digits of the IBAN are wrong.</summary>
    public const string IbanChecksumInvalid = "iban_checksum_invalid";

    /// <summary>Writes an optional amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text, or <see langword="null"/> when there is no amount.</returns>
    public static string? Money(decimal? value) => value is { } amount ? FrontierDecimals.Money(amount) : null;

    /// <summary>Lists the warnings about an IBAN.</summary>
    /// <param name="iban">The IBAN.</param>
    /// <returns>The warnings, none when the IBAN is blank or its check digits are right.</returns>
    public static IReadOnlyList<string> IbanWarnings(string? iban) =>
        string.IsNullOrEmpty(iban) || IbanChecks.IsChecksumValid(iban) ? [] : [IbanChecksumInvalid];
}
