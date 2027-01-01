// <copyright file="RecalculateOptimizationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The recalculate optimization command.</summary>
/// <param name="WarehouseId">The warehouse id.</param>
public sealed record RecalculateOptimizationCommand(Guid? WarehouseId) : ICommand<RecalculationSummaryDto>, ITransactionalRequest;
