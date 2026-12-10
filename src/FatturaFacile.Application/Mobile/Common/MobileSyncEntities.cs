// <copyright file="MobileSyncEntities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Sync;

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The entities the offline delta sync exposes (Laravel "mobile.sync_entities"); the bootstrap payload announces them.
/// </summary>
public static class MobileSyncEntities
{
    /// <summary>Gets the names of the entities of the offline sync.</summary>
    public static IReadOnlyList<string> Names { get; } = [.. MobileSyncCatalog.All.Select(e => e.Name)];
}
