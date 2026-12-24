// <copyright file="TaxCredit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>A tax credit available for horizontal offset ("tpc_tax_credits").</summary>
public sealed class TaxCredit : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the codice tributo.</summary>
    public string TaxCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of credit, see <see cref="TaxCreditTypes"/>.</summary>
    public string CreditType { get; set; } = string.Empty;

    /// <summary>Gets or sets the year the credit accrued.</summary>
    public int CreditYear { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the accrued amount.</summary>
    public decimal OriginalAmount { get; set; }

    /// <summary>Gets or sets the amount reserved by F24 lines.</summary>
    public decimal UsedAmount { get; set; }

    /// <summary>Gets or sets the first day the credit can be offset.</summary>
    public DateOnly? AvailableFrom { get; set; }

    /// <summary>Gets or sets the last day the credit can be offset.</summary>
    public DateOnly? ExpiresOn { get; set; }

    /// <summary>Gets or sets the origin of the credit.</summary>
    public string Source { get; set; } = "manual";

    /// <summary>Gets or sets the record the credit comes from.</summary>
    public Guid? SourceId { get; set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
