// <copyright file="ChildcareFeePlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>A fee plan: a flat monthly fee or a fee per attended day, plus a price per meal (table "cc_fee_plans").</summary>
public sealed class ChildcareFeePlan : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the basis: monthly_flat or per_day.</summary>
    public string Basis { get; set; } = string.Empty;

    /// <summary>Gets or sets the fee.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the price of a meal.</summary>
    public decimal MealAmount { get; set; }

    /// <summary>Gets or sets the tax rate.</summary>
    public decimal TaxRate { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
