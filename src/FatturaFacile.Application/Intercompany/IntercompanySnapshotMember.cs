// <copyright file="IntercompanySnapshotMember.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// An entity as the snapshot of a run keeps it.
/// </summary>
/// <param name="TenantId">The entity.</param>
/// <param name="Name">The name.</param>
/// <param name="OwnershipPercentage">The directly held share.</param>
/// <param name="ConsolidationMethod">The consolidation method.</param>
/// <param name="IsParent">Whether it is the parent.</param>
/// <param name="HolderTenantId">The holder, if any.</param>
/// <param name="Currency">The currency of the entity.</param>
/// <param name="ConsolidationBasis">The basis of the ledger window.</param>
public sealed record IntercompanySnapshotMember(
    Guid TenantId,
    string Name,
    decimal OwnershipPercentage,
    string ConsolidationMethod,
    bool IsParent,
    Guid? HolderTenantId,
    string Currency,
    string ConsolidationBasis);
