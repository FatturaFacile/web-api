// <copyright file="Us1099Vocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The fixed vocabularies and rules of the US 1099 data (Laravel "Us1099Recipient::Forms" and "TinTypes" and "Us1099Payment::Boxes"):
/// the information returns, their boxes with the amount from which a box must be reported, the types of taxpayer identification
/// number and the format of that number.
/// </summary>
public static partial class Us1099Vocabulary
{
    /// <summary>
    /// The form for nonemployee compensation, the default form of a recipient.
    /// </summary>
    public const string FormNec = "1099-NEC";

    /// <summary>
    /// The form for miscellaneous income.
    /// </summary>
    public const string FormMisc = "1099-MISC";

    /// <summary>
    /// The employer identification number type, the default of a recipient.
    /// </summary>
    public const string TinEin = "ein";

    /// <summary>
    /// The social security number type.
    /// </summary>
    public const string TinSsn = "ssn";

    /// <summary>
    /// The only currency of the 1099 payments.
    /// </summary>
    public const string Currency = "USD";

    /// <summary>
    /// The amount at which most boxes must be reported (the IRS reporting threshold).
    /// </summary>
    public const decimal ReportingThreshold = 600m;

    /// <summary>
    /// The smallest amount that counts for a box reported from the first cent (the federal income tax withheld).
    /// </summary>
    public const decimal AnyAmount = 0.01m;

    /// <summary>
    /// The amount at which the royalties of a 1099-MISC must be reported.
    /// </summary>
    public const decimal RoyaltiesThreshold = 10m;

    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, decimal>> BoxThresholds =
        new Dictionary<string, IReadOnlyDictionary<string, decimal>>(StringComparer.Ordinal)
        {
            [FormNec] = new Dictionary<string, decimal>(StringComparer.Ordinal)
            {
                ["1"] = ReportingThreshold,
                ["4"] = AnyAmount,
            },
            [FormMisc] = new Dictionary<string, decimal>(StringComparer.Ordinal)
            {
                ["1"] = ReportingThreshold,
                ["2"] = RoyaltiesThreshold,
                ["3"] = ReportingThreshold,
                ["4"] = AnyAmount,
                ["6"] = ReportingThreshold,
                ["10"] = ReportingThreshold,
            },
        };

    /// <summary>
    /// Gets the forms.
    /// </summary>
    public static IReadOnlyList<string> Forms { get; } = [FormNec, FormMisc];

    /// <summary>
    /// Gets the types of taxpayer identification number.
    /// </summary>
    public static IReadOnlyList<string> TinTypes { get; } = [TinEin, TinSsn];

    [GeneratedRegex("^(?:[0-9]{2}-[0-9]{7}|[0-9]{3}-[0-9]{2}-[0-9]{4}|[0-9]{9})\\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TinPattern { get; }

    /// <summary>
    /// Determines whether a text is a form (case-sensitive).
    /// </summary>
    /// <param name="form">The text.</param>
    /// <returns><see langword="true"/> for a form.</returns>
    public static bool IsForm(string? form) => form is not null && Forms.Contains(form, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a text is a type of taxpayer identification number (case-sensitive).
    /// </summary>
    /// <param name="type">The text.</param>
    /// <returns><see langword="true"/> for a type.</returns>
    public static bool IsTinType(string? type) => type is not null && TinTypes.Contains(type, StringComparer.Ordinal);

    /// <summary>
    /// Gets the boxes of a form.
    /// </summary>
    /// <param name="form">The form.</param>
    /// <returns>The box numbers, or an empty list for an unknown form.</returns>
    public static IReadOnlyList<string> BoxesOf(string? form) => ThresholdsOf(form) is { } boxes ? [.. boxes.Keys] : [];

    /// <summary>
    /// Determines whether a box belongs to a form.
    /// </summary>
    /// <param name="form">The form.</param>
    /// <param name="box">The box number.</param>
    /// <returns><see langword="true"/> when the form has the box.</returns>
    public static bool IsBox(string? form, string? box) => box is not null && ThresholdsOf(form)?.ContainsKey(box) == true;

    /// <summary>
    /// Gets the amount from which a box must be reported.
    /// </summary>
    /// <param name="form">The form.</param>
    /// <param name="box">The box number.</param>
    /// <returns>The threshold, or <see langword="null"/> when the form has no such box.</returns>
    public static decimal? ThresholdOf(string? form, string? box) =>
        box is not null && ThresholdsOf(form) is { } boxes && boxes.TryGetValue(box, out var threshold) ? threshold : null;

    /// <summary>
    /// Determines whether a text is a taxpayer identification number: an EIN (nine digits, with a dash after the second) or an SSN
    /// (nine digits, with dashes after the third and the fifth), the dashes being optional.
    /// </summary>
    /// <param name="tin">The text.</param>
    /// <returns><see langword="true"/> for a number in one of the two formats.</returns>
    public static bool IsTin(string? tin) => tin is not null && TinPattern.IsMatch(tin);

    /// <summary>
    /// Gets the last four digits of a taxpayer identification number.
    /// </summary>
    /// <param name="tin">The number, with or without dashes.</param>
    /// <returns>The last four digits.</returns>
    /// <exception cref="ArgumentException">The text is not a taxpayer identification number.</exception>
    public static string TinLast4(string tin) =>
        IsTin(tin) ? tin[^4..] : throw new ArgumentException("The taxpayer identification number is not valid.", nameof(tin));

    private static IReadOnlyDictionary<string, decimal>? ThresholdsOf(string? form) =>
        form is not null && BoxThresholds.TryGetValue(form, out var boxes) ? boxes : null;
}
