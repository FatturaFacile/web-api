// <copyright file="MobileSyncListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// The entities the signed-in user may sync and the size of a page.
/// </summary>
/// <param name="Entities">The names of the entities.</param>
/// <param name="PageSize">The default size of a page.</param>
public sealed record MobileSyncListing(IReadOnlyList<string> Entities, int PageSize);
