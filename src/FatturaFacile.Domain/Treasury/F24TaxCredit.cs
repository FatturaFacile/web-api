// <copyright file="F24TaxCredit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>A tax credit available for compensation, table "f24_tax_credits" (Laravel "F24TaxCredit").</summary>
public sealed class F24TaxCredit : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the tributo code.</summary>
    public string TaxCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the reference year.</summary>
    public string ReferenceYear { get; set; } = string.Empty;

    /// <summary>Gets or sets the credit available.</summary>
    public decimal AvailableAmount { get; set; }

    /// <summary>Gets or sets the credit already compensated.</summary>
    public decimal UsedAmount { get; set; }

    /// <summary>Gets or sets the origin of the credit.</summary>
    public string? Origin { get; set; }

    /// <summary>Gets the credit still available.</summary>
    public decimal RemainingAmount => AvailableAmount - UsedAmount;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
