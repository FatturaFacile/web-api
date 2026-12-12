// <copyright file="BankAccountPatterns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// The formats of the bank identifiers of a bank account (Laravel "StoreBankAccountRequest").
/// </summary>
public static partial class BankAccountPatterns
{
    [GeneratedRegex("^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BicPattern { get; }

    [GeneratedRegex("^(CH|LI)[0-9]{2}3[01][0-9]{3}[0-9A-Z]{12}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex QrIbanPattern { get; }

    [GeneratedRegex("^3[01][0-9]{3}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex QrIidPattern { get; }

    [GeneratedRegex("^[0-9]{6,9}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BesrPattern { get; }

    /// <summary>
    /// Determines whether a value is a BIC of 8 or 11 characters.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a BIC.</returns>
    public static bool IsBic(string value) => BicPattern.IsMatch(value ?? string.Empty);

    /// <summary>
    /// Determines whether a value looks like a QR-IBAN (a Swiss or Liechtenstein IBAN with an institution identifier of 30000 to 31999).
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a QR-IBAN.</returns>
    public static bool IsQrIban(string value) => QrIbanPattern.IsMatch(value ?? string.Empty);

    /// <summary>
    /// Determines whether a value is the institution identifier of a QR-IBAN.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for an institution identifier.</returns>
    public static bool IsQrIid(string value) => QrIidPattern.IsMatch(value ?? string.Empty);

    /// <summary>
    /// Determines whether a value is a BESR participant number of 6 to 9 digits.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a participant number.</returns>
    public static bool IsBesrId(string value) => BesrPattern.IsMatch(value ?? string.Empty);

    /// <summary>
    /// Determines whether a value is an ISO 4217 style currency code: three letters.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for three letters.</returns>
    public static bool IsCurrency(string value) => value is { Length: 3 } && value.All(char.IsAsciiLetter);
}
