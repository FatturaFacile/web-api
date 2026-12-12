// <copyright file="ApplyInventoryLandedCostCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Applies a draft landed cost: stores the shares, raises the layers and the weighted average cost and books the entry.
/// </summary>
/// <param name="Id">The document.</param>
public sealed record ApplyInventoryLandedCostCommand(Guid Id) : ICommand<InventoryLandedCostDocumentDto>, ITransactionalRequest;
