// <copyright file="ParticipantLookupCriteria.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// What the participant directory is asked for: exactly one identifier, in its canonical notation.
/// </summary>
public sealed record ParticipantLookupCriteria
{
    private ParticipantLookupCriteria(string type, string value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>Gets the kind of identifier, one of <see cref="EbillLookupTypes"/>.</summary>
    public string Type { get; }

    /// <summary>Gets the identifier.</summary>
    public string Value { get; }

    /// <summary>
    /// Builds the criteria of an identifier.
    /// </summary>
    /// <param name="type">The kind of identifier.</param>
    /// <param name="value">The identifier in any notation.</param>
    /// <returns>The criteria, or <see langword="null"/> for an unknown kind or an invalid UID.</returns>
    public static ParticipantLookupCriteria? Create(string type, string value)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(value);
        var canonical = type switch
        {
            EbillLookupTypes.Uid => EbillUid.Normalize(value),
            EbillLookupTypes.ParticipantId => value.Trim(),
            EbillLookupTypes.Iban => CanonicalIban(value),
            EbillLookupTypes.Email => Lower(value.Trim()),
            _ => null,
        };
        return canonical is null ? null : new ParticipantLookupCriteria(type, canonical);
    }

    /// <summary>
    /// Writes an IBAN without blanks, in upper case.
    /// </summary>
    /// <param name="value">The IBAN as typed.</param>
    /// <returns>The canonical IBAN.</returns>
    public static string CanonicalIban(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return string.Concat(value.Where(c => !char.IsWhiteSpace(c)).Select(char.ToUpperInvariant));
    }

    /// <summary>
    /// Gets the key of the cached answer: the identifier itself is not stored.
    /// </summary>
    /// <returns>The SHA-256 of the kind and the identifier, in hexadecimal.</returns>
    public string CacheKey() => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(Type + "|" + Value)));

    private static string Lower(string value) => string.Concat(value.Select(char.ToLowerInvariant));
}
