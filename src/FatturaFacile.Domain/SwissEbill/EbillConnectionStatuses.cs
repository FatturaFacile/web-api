// <copyright file="EbillConnectionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The outcome of the last connection test of an issuer.
/// </summary>
public static class EbillConnectionStatuses
{
    /// <summary>Never tested, or changed since the last test.</summary>
    public const string Untested = "untested";

    /// <summary>Reachable and authenticated.</summary>
    public const string Connected = "connected";

    /// <summary>Unreachable or refused.</summary>
    public const string Failed = "failed";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Untested, Connected, Failed];
}
