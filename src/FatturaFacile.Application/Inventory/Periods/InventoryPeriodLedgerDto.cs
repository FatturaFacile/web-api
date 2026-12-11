// <copyright file="InventoryPeriodLedgerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// The reconciliation of an inventory closing with the general ledger.
/// </summary>
/// <param name="InventoryBalance">The balance of the inventory accounts at the period end, or <see langword="null"/> before the reconciliation.</param>
/// <param name="Adjustment">The difference posted.</param>
/// <param name="JournalEntryId">The journal entry posted, if any.</param>
public sealed record InventoryPeriodLedgerDto(string? InventoryBalance, string Adjustment, Guid? JournalEntryId);
