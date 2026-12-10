// <copyright file="ReconcileInventoryCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Submits the differences of a count (owner or admin): every counted line that differs from its system quantity becomes an adjustment
/// line valued at the snapshot cost. Within the approval limits the adjustment is posted at once and the count is reconciled; above them
/// the count waits for approval.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record ReconcileInventoryCountCommand(Guid Id) : ICommand<InventoryAdjustmentDto>, ITransactionalRequest;
