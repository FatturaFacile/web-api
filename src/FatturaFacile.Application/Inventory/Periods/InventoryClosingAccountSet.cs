// <copyright file="InventoryClosingAccountSet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// The ledger accounts of an inventory closing journal.
/// </summary>
/// <param name="InventoryAccountId">The inventory account.</param>
/// <param name="GainAccountId">The account that takes a valuation above the ledger.</param>
/// <param name="LossAccountId">The account that takes a valuation below the ledger.</param>
public sealed record InventoryClosingAccountSet(Guid InventoryAccountId, Guid GainAccountId, Guid LossAccountId);
