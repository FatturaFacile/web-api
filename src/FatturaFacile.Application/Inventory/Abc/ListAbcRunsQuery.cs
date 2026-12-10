// <copyright file="ListAbcRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Lists the stored ABC runs, newest first (at most 100), without their items.
/// </summary>
/// <param name="WarehouseId">The warehouse to limit the list to; a malformed identifier matches nothing.</param>
/// <param name="FilterRequested">Whether the request filters by warehouse at all.</param>
public sealed record ListAbcRunsQuery(Guid? WarehouseId, bool FilterRequested) : IQuery<IReadOnlyList<AbcRunDto>>;
