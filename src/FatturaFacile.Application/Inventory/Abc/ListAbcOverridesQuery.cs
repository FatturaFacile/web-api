// <copyright file="ListAbcOverridesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Lists the manual ABC class decisions, newest first (at most 200).
/// </summary>
/// <param name="StockItemId">The stock item to limit the list to; an unknown or malformed item matches nothing.</param>
/// <param name="FilterRequested">Whether the request filters by stock item at all.</param>
public sealed record ListAbcOverridesQuery(Guid? StockItemId, bool FilterRequested) : IQuery<IReadOnlyList<AbcOverrideDto>>;
