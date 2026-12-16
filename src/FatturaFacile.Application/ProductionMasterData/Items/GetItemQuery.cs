// <copyright file="GetItemQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Reads an item.</summary>
/// <param name="Id">The item.</param>
public sealed record GetItemQuery(Guid Id) : IQuery<ItemDto>;
