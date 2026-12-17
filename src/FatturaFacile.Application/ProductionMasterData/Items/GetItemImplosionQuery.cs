// <copyright file="GetItemImplosionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Walks up the bills from an item to the final products.</summary>
/// <param name="Id">The item.</param>
/// <param name="Date">The effective date, today when null.</param>
public sealed record GetItemImplosionQuery(Guid Id, string? Date) : IQuery<ImplosionDto>;
