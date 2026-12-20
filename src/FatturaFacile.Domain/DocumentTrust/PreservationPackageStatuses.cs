// <copyright file="PreservationPackageStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The states of a preservation package.</summary>
public static class PreservationPackageStatuses
{
    /// <summary>Documents can still be added.</summary>
    public const string Open = "open";

    /// <summary>The package was closed and sealed with a hash.</summary>
    public const string Closed = "closed";

    /// <summary>The files were destroyed after the retention.</summary>
    public const string Disposed = "disposed";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Closed, Disposed];
}
