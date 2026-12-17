// <copyright file="GetItemWhereUsedQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Boms;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Lists the bill revisions that use an item as a component.</summary>
/// <param name="Id">The item.</param>
public sealed record GetItemWhereUsedQuery(Guid Id) : IQuery<IReadOnlyList<BomDto>>;
