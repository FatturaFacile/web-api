// <copyright file="AssociationDonorTaxCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>The cumulative annual certificate of the donations of one donor; a cancelled one keeps its number.</summary>
public sealed class AssociationDonorTaxCertificate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company that owns the row.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the donor.</summary>
    public Guid DonorId { get; set; }

    /// <summary>Gets or sets the year of the donations.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the printed number.</summary>
    public string CertificateNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the number inside the year.</summary>
    public int SequentialNumber { get; set; }

    /// <summary>Gets or sets the jurisdiction (CH or IT).</summary>
    public string Jurisdiction { get; set; } = "IT";

    /// <summary>Gets or sets the deductible total.</summary>
    public decimal TotalDeductibleAmount { get; set; }

    /// <summary>Gets or sets the total that is not deductible.</summary>
    public decimal TotalNonDeductibleAmount { get; set; }

    /// <summary>Gets or sets the number of donations covered.</summary>
    public int DonationsCount { get; set; }

    /// <summary>Gets or sets the day of issue.</summary>
    public DateOnly IssuedOn { get; set; }

    /// <summary>Gets or sets the protected snapshot of the holder.</summary>
    public string HolderProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the cancellation instant.</summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>Gets or sets the cancellation reason.</summary>
    public string? CancellationReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
