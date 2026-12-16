// <copyright file="CreditPromiseToPay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>A promise to pay of a customer on a collection case; the Laravel table "credit_promises_to_pay".</summary>
public sealed class CreditPromiseToPay : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the case.</summary>
    public Guid CaseId { get; set; }

    /// <summary>Gets or sets the amount promised.</summary>
    public decimal PromisedAmount { get; set; }

    /// <summary>Gets or sets the day the customer promised to pay.</summary>
    public DateOnly PromisedOn { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="CreditPromiseStatuses"/>.</summary>
    public string Status { get; set; } = CreditPromiseStatuses.Pending;

    /// <summary>Gets or sets the amount the customer paid.</summary>
    public decimal? PaidAmount { get; set; }

    /// <summary>Gets or sets the day the promise was closed.</summary>
    public DateOnly? ResolvedOn { get; set; }

    /// <summary>Gets or sets the user who recorded the promise.</summary>
    public Guid? RecordedBy { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
