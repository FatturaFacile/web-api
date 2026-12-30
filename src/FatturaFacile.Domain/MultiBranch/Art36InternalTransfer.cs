// <copyright file="Art36InternalTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MultiBranch;

/// <summary>An internal transfer invoice between two separate activities (Art. 36 co. 5 DPR 633/72, table "art36_internal_transfers").</summary>
public sealed class Art36InternalTransfer : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the transferring activity.</summary>
    public Guid FromActivityId { get; set; }

    /// <summary>Gets or sets the receiving activity.</summary>
    public Guid ToActivityId { get; set; }

    /// <summary>Gets or sets the issuing branch.</summary>
    public Guid? BranchId { get; set; }

    /// <summary>Gets or sets the sequence that numbered the invoice.</summary>
    public Guid? SequenceId { get; set; }

    /// <summary>Gets or sets the number of the invoice.</summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the date of the transfer.</summary>
    public DateOnly TransferDate { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the taxable amount.</summary>
    public decimal TaxableAmount { get; set; }

    /// <summary>Gets or sets the VAT rate.</summary>
    public decimal VatRate { get; set; }

    /// <summary>Gets or sets the VAT.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the deductible percentage of the receiving activity.</summary>
    public decimal DeductionPercentage { get; set; }

    /// <summary>Gets or sets the deductible VAT.</summary>
    public decimal DeductibleVat { get; set; }

    /// <summary>Gets or sets the line of the sales register.</summary>
    public Guid? SalesRegisterEntryId { get; set; }

    /// <summary>Gets or sets the line of the purchases register.</summary>
    public Guid? PurchaseRegisterEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
