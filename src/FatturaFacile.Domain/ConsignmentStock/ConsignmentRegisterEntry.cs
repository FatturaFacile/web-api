// <copyright file="ConsignmentRegisterEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ConsignmentStock;

/// <summary>
/// A line of the register of Art. 50 co. 5-bis DL 331/1993.
/// </summary>
public sealed class ConsignmentRegisterEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the progressive number.</summary>
    public int EntryNumber { get; set; }

    /// <summary>Gets or sets the agreement.</summary>
    public Guid AgreementId { get; set; }

    /// <summary>Gets or sets the lot.</summary>
    public Guid? LotPositionId { get; set; }

    /// <summary>Gets or sets the date.</summary>
    public DateOnly EntryDate { get; set; }

    /// <summary>Gets or sets the movement type.</summary>
    public string MovementType { get; set; } = ConsignmentVocabulary.Dispatch;

    /// <summary>Gets or sets the direction.</summary>
    public string Direction { get; set; } = ConsignmentVocabulary.Outbound;

    /// <summary>Gets or sets the partner.</summary>
    public Guid PartnerId { get; set; }

    /// <summary>Gets or sets the VAT number of the partner.</summary>
    public string? PartnerVatNumber { get; set; }

    /// <summary>Gets or sets the country of the partner.</summary>
    public string? PartnerCountry { get; set; }

    /// <summary>Gets or sets the delivery note number.</summary>
    public string? DdtNumber { get; set; }

    /// <summary>Gets or sets the delivery note date.</summary>
    public DateOnly? DdtDate { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the batch or serial number.</summary>
    public string? BatchOrSerialNumber { get; set; }

    /// <summary>Gets or sets the loaded quantity.</summary>
    public decimal QuantityLoaded { get; set; }

    /// <summary>Gets or sets the unloaded quantity.</summary>
    public decimal QuantityUnloaded { get; set; }

    /// <summary>Gets or sets the returned quantity.</summary>
    public decimal QuantityReturned { get; set; }

    /// <summary>Gets or sets the number of the invoice or order.</summary>
    public string? InvoiceReference { get; set; }

    /// <summary>Gets or sets the invoice.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the INTRA section.</summary>
    public string? IntrastatSection { get; set; }

    /// <summary>Gets or sets the key of the fiscal note.</summary>
    public string? FiscalNote { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
