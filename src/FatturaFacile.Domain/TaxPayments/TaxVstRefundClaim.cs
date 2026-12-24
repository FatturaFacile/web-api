// <copyright file="TaxVstRefundClaim.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>A refund claim of the Verrechnungssteuer, ESTV form 25 ("tpc_vst_refund_claims").</summary>
public sealed class TaxVstRefundClaim : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the declaration the claim comes from.</summary>
    public Guid? DeclarationId { get; set; }

    /// <summary>Gets or sets the claimant.</summary>
    public string? ClaimantName { get; set; }

    /// <summary>Gets or sets the year of the claim.</summary>
    public int ClaimYear { get; set; }

    /// <summary>Gets or sets the due date of the benefit.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the gross income.</summary>
    public decimal GrossIncome { get; set; }

    /// <summary>Gets or sets the tax rate percentage.</summary>
    public decimal RatePercent { get; set; }

    /// <summary>Gets or sets the tax withheld.</summary>
    public decimal WithheldAmount { get; set; }

    /// <summary>Gets or sets the amount claimed.</summary>
    public decimal RefundAmount { get; set; }

    /// <summary>Gets or sets the day the right to the refund expires.</summary>
    public DateOnly ClaimDeadline { get; set; }

    /// <summary>Gets or sets the status, see <see cref="TaxVstStatuses"/>.</summary>
    public string Status { get; set; } = TaxVstStatuses.Draft;

    /// <summary>Gets or sets the instant of the filing.</summary>
    public DateTime? FiledAt { get; set; }

    /// <summary>Gets or sets the day of the refund.</summary>
    public DateOnly? RefundedOn { get; set; }

    /// <summary>Gets or sets the amount received.</summary>
    public decimal? RefundedAmount { get; set; }

    /// <summary>Gets or sets the fields of the form as JSON text.</summary>
    public string? FormData { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
