// <copyright file="CpqSignatureLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// The electronic signature levels of a proposal (Laravel "SignatureLevel").
/// </summary>
public static class CpqSignatureLevels
{
    /// <summary>A simple signature confirmed by a one-time password.</summary>
    public const string SesOtp = "ses_otp";

    /// <summary>An advanced signature by a trust service provider.</summary>
    public const string Aes = "aes";

    /// <summary>A qualified signature by a trust service provider.</summary>
    public const string Qes = "qes";

    /// <summary>Gets every level.</summary>
    public static IReadOnlyList<string> All { get; } = [SesOtp, Aes, Qes];

    /// <summary>
    /// Determines whether a level is known.
    /// </summary>
    /// <param name="level">The level.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? level) => level is not null && All.Contains(level, StringComparer.Ordinal);
}
