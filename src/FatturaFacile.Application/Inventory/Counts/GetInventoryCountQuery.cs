// <copyright file="GetInventoryCountQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Gets a count session with its warehouse and counting lines.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record GetInventoryCountQuery(Guid Id) : IQuery<InventoryCountSessionDto>;
