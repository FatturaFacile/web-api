// <copyright file="CandidateFingerprint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.MasterData;

/// <summary>The identity of a finding, so it is queued once.</summary>
public static class CandidateFingerprint
{
    /// <summary>The identity of a pair of stored partners, whatever their order.</summary>
    /// <param name="first">The first.</param>
    /// <param name="second">The second.</param>
    /// <returns>The fingerprint.</returns>
    public static string Pair(Guid first, Guid second) => first.CompareTo(second) < 0 ? $"{first:N}:{second:N}" : $"{second:N}:{first:N}";

    /// <summary>The identity of a stored partner and an unsaved record.</summary>
    /// <param name="existing">The partner.</param>
    /// <param name="payload">The record.</param>
    /// <returns>The fingerprint.</returns>
    public static string Incoming(Guid existing, string payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return $"{existing:N}:{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload)))[..32]}";
    }
}
