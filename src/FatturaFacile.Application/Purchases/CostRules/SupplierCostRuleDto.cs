// <copyright file="SupplierCostRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// A supplier cost rule as exposed by the API (every stored column except "deleted_at").
/// </summary>
/// <param name="Id">The rule identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="SupplierId">The supplier contact.</param>
/// <param name="Keyword">The keyword a line description has to contain, or <see langword="null"/> for every line.</param>
/// <param name="CostAccountId">The cost account.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record SupplierCostRuleDto(
    Guid Id,
    Guid? TenantId,
    Guid SupplierId,
    string? Keyword,
    Guid CostAccountId,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
