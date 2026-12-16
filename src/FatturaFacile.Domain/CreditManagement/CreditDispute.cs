// <copyright file="CreditDispute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>A dispute raised by a customer on an invoice, with its resolution; the Laravel table "credit_disputes".</summary>
public sealed class CreditDispute : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the collection case the dispute joined.</summary>
    public Guid? CaseId { get; set; }

    /// <summary>Gets or sets the disputed invoice.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the amount in dispute.</summary>
    public decimal DisputedAmount { get; set; }

    /// <summary>Gets or sets the reason, one of <see cref="CreditDisputeStatuses.ReasonCodes"/>.</summary>
    public string ReasonCode { get; set; } = "other";

    /// <summary>Gets or sets the status, one of <see cref="CreditDisputeStatuses"/>.</summary>
    public string Status { get; set; } = CreditDisputeStatuses.Open;

    /// <summary>Gets or sets the day the dispute was raised.</summary>
    public DateOnly OpenedOn { get; set; }

    /// <summary>Gets or sets the day the dispute was decided.</summary>
    public DateOnly? ResolvedOn { get; set; }

    /// <summary>Gets or sets the amount credited to the customer when the dispute is upheld.</summary>
    public decimal? CreditedAmount { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the note of the decision.</summary>
    public string? ResolutionNote { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
