// <copyright file="AttBuckets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The two balances of the time bank.</summary>
public static class AttBuckets
{
    /// <summary>The flexitime balance (Gleitzeit, banca ore).</summary>
    public const string Gleitzeit = "gleitzeit";

    /// <summary>The statutory overtime owed (Ueberzeit, art. 12 and 13 ArG).</summary>
    public const string UeberzeitArg = "ueberzeit_arg";

    /// <summary>Gets the balances.</summary>
    public static IReadOnlyList<string> All { get; } = [Gleitzeit, UeberzeitArg];
}
