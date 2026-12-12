// <copyright file="GetPackingListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Gets a packing list with its packages ("GET /api/v1/inventory/packing-lists/{id}").
/// </summary>
/// <param name="Id">The packing list.</param>
public sealed record GetPackingListQuery(Guid Id) : IQuery<PackingListDto>;
