// <copyright file="CreditInsuranceCover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The cover the insurer grants on one customer under a policy; the Laravel table "credit_insurance_covers".</summary>
public sealed class CreditInsuranceCover : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the policy.</summary>
    public Guid PolicyId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the amount of receivables insured on the customer.</summary>
    public decimal InsuredLimit { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="CreditInsuranceCoverStatuses"/>.</summary>
    public string Status { get; set; } = CreditInsuranceCoverStatuses.Granted;

    /// <summary>Gets or sets the day the cover was granted.</summary>
    public DateOnly? GrantedOn { get; set; }

    /// <summary>Gets or sets the last day of the cover.</summary>
    public DateOnly? ExpiresOn { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
