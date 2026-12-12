// <copyright file="GetInventoryLandedCostQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Gets a landed cost document; a draft shows its live allocation preview.
/// </summary>
/// <param name="Id">The document.</param>
public sealed record GetInventoryLandedCostQuery(Guid Id) : IQuery<InventoryLandedCostDocumentDto>;
