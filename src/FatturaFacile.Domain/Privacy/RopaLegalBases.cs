// <copyright file="RopaLegalBases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The legal bases of a processing activity (GDPR art. 6).
/// </summary>
public static class RopaLegalBases
{
    /// <summary>
    /// Consent of the data subject.
    /// </summary>
    public const string Consent = "consent";

    /// <summary>
    /// Performance of a contract.
    /// </summary>
    public const string Contract = "contract";

    /// <summary>
    /// A legal obligation.
    /// </summary>
    public const string LegalObligation = "legal_obligation";

    /// <summary>
    /// Vital interests.
    /// </summary>
    public const string VitalInterests = "vital_interests";

    /// <summary>
    /// A public interest task.
    /// </summary>
    public const string PublicInterest = "public_interest";

    /// <summary>
    /// A legitimate interest.
    /// </summary>
    public const string LegitimateInterest = "legitimate_interest";

    /// <summary>
    /// Gets every value.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Consent, Contract, LegalObligation, VitalInterests, PublicInterest, LegitimateInterest];

    /// <summary>
    /// Determines whether a value is one of the known values.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
