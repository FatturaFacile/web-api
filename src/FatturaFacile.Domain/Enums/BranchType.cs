// <copyright file="BranchType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Enums;

/// <summary>
/// Kind of a branch location (Laravel "Modules\MultiBranch\Domain\Enums\BranchType").
/// </summary>
public enum BranchType
{
    /// <summary>
    /// Registered office (persisted as "Headquarters_SedeLegale").
    /// </summary>
    Headquarters = 0,

    /// <summary>
    /// Registered branch, ZEFIX branch or REA local unit (persisted as "RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA").
    /// </summary>
    RegisteredBranch = 1,

    /// <summary>
    /// Retail store (persisted as "RetailStore").
    /// </summary>
    RetailStore = 2,

    /// <summary>
    /// Warehouse or logistics hub (persisted as "WarehouseHub").
    /// </summary>
    WarehouseHub = 3,
}
