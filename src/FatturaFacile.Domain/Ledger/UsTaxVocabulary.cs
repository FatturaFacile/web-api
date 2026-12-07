// <copyright file="UsTaxVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The fixed vocabularies of the US sales tax data (Laravel "UsTaxJurisdiction::Levels", "UsTaxNexus::Types" and
/// "UsTaxExemptionCertificate::Reasons"): the levels of a jurisdiction, the nexus types and the exemption reasons.
/// </summary>
public static class UsTaxVocabulary
{
    /// <summary>
    /// The state level jurisdiction.
    /// </summary>
    public const string LevelState = "state";

    /// <summary>
    /// The county level jurisdiction.
    /// </summary>
    public const string LevelCounty = "county";

    /// <summary>
    /// The city level jurisdiction.
    /// </summary>
    public const string LevelCity = "city";

    /// <summary>
    /// The special district jurisdiction, matched by the prefix of the ZIP code.
    /// </summary>
    public const string LevelSpecial = "special";

    /// <summary>
    /// The default reason of an exemption certificate.
    /// </summary>
    public const string ReasonResale = "resale";

    /// <summary>
    /// Gets the levels of a jurisdiction.
    /// </summary>
    public static IReadOnlyList<string> Levels { get; } = [LevelState, LevelCounty, LevelCity, LevelSpecial];

    /// <summary>
    /// Gets the types of a nexus.
    /// </summary>
    public static IReadOnlyList<string> NexusTypes { get; } = ["physical", "economic", "affiliate", "marketplace"];

    /// <summary>
    /// Gets the reasons of an exemption certificate.
    /// </summary>
    public static IReadOnlyList<string> Reasons { get; } = [ReasonResale, "government", "nonprofit", "agricultural", "manufacturing", "other"];

    /// <summary>
    /// Determines whether a text is a level (case-sensitive).
    /// </summary>
    /// <param name="level">The text.</param>
    /// <returns><see langword="true"/> for a level.</returns>
    public static bool IsLevel(string? level) => level is not null && Levels.Contains(level, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a text is a nexus type (case-sensitive).
    /// </summary>
    /// <param name="type">The text.</param>
    /// <returns><see langword="true"/> for a nexus type.</returns>
    public static bool IsNexusType(string? type) => type is not null && NexusTypes.Contains(type, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a text is an exemption reason (case-sensitive).
    /// </summary>
    /// <param name="reason">The text.</param>
    /// <returns><see langword="true"/> for a reason.</returns>
    public static bool IsReason(string? reason) => reason is not null && Reasons.Contains(reason, StringComparer.Ordinal);

    /// <summary>
    /// Gets the field a jurisdiction of a level must carry: the county, the city or the ZIP prefix.
    /// </summary>
    /// <param name="level">The level.</param>
    /// <returns>The API field name, or <see langword="null"/> for a state.</returns>
    public static string? RequiredLocator(string level) => level switch
    {
        LevelCounty => "county",
        LevelCity => "city",
        LevelSpecial => "zip_prefix",
        _ => null,
    };

    /// <summary>
    /// Normalizes a state code: two letters, upper case.
    /// </summary>
    /// <param name="state">The raw code.</param>
    /// <returns>The code in upper case.</returns>
    /// <exception cref="ArgumentException">The code is not made of two letters.</exception>
    public static string NormalizeState(string? state) =>
        state is { Length: 2 } && state.All(char.IsAsciiLetter)
            ? state.ToUpperInvariant()
            : throw new ArgumentException("The state must be made of two letters.", nameof(state));
}
