// <copyright file="ListSyncEntitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// Lists the entities the signed-in user may sync offline and the size of a page (Laravel "MobileSyncController@entities").
/// </summary>
public sealed record ListSyncEntitiesQuery : IQuery<MobileSyncListing>;
