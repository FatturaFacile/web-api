// <copyright file="AssetStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The lifecycle statuses of an asset (Laravel "AssetLifecycleService").</summary>
public static class AssetStatuses
{
    /// <summary>The asset is registered and nothing is posted yet.</summary>
    public const string Registered = "registered";

    /// <summary>The asset is capitalized.</summary>
    public const string Capitalized = "capitalized";

    /// <summary>The asset is commissioned.</summary>
    public const string Commissioned = "commissioned";

    /// <summary>The asset is in service.</summary>
    public const string InService = "in_service";

    /// <summary>The asset is disposed.</summary>
    public const string Disposed = "disposed";

    /// <summary>The asset is sold.</summary>
    public const string Sold = "sold";

    /// <summary>The asset is retired.</summary>
    public const string Retired = "retired";

    /// <summary>The asset is closed.</summary>
    public const string Closed = "closed";

    /// <summary>The asset was written down by an impairment.</summary>
    public const string Impaired = "impaired";

    /// <summary>The asset was revalued.</summary>
    public const string Revalued = "revalued";

    /// <summary>The asset is under maintenance.</summary>
    public const string UnderMaintenance = "under_maintenance";

    /// <summary>The asset is active.</summary>
    public const string Active = "active";

    /// <summary>Gets the statuses of an asset that left the books.</summary>
    public static IReadOnlyList<string> ClosedStatuses { get; } = [Disposed, Sold, Retired, Closed];

    /// <summary>Gets the statuses of an asset that is capitalized.</summary>
    public static IReadOnlyList<string> CapitalizedStatuses { get; } = [Capitalized, Commissioned, InService, Active, Revalued, Impaired, UnderMaintenance];
}
