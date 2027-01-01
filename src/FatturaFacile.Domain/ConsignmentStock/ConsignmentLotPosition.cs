// <copyright file="ConsignmentLotPosition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ConsignmentStock;

/// <summary>
/// The goods of one delivery note line held by the partner.
/// </summary>
public sealed class ConsignmentLotPosition : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the agreement.</summary>
    public Guid AgreementId { get; set; }

    /// <summary>Gets or sets our delivery note, for an outbound agreement.</summary>
    public Guid? SourceDeliveryNoteId { get; set; }

    /// <summary>Gets or sets the delivery note number.</summary>
    public string? SourceDdtNumber { get; set; }

    /// <summary>Gets or sets the delivery note date.</summary>
    public DateOnly? SourceDdtDate { get; set; }

    /// <summary>Gets or sets the delivery date.</summary>
    public DateOnly DeliveryDate { get; set; }

    /// <summary>Gets or sets the statutory deadline.</summary>
    public DateOnly DeadlineDate { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the batch or serial number.</summary>
    public string? BatchOrSerialNumber { get; set; }

    /// <summary>Gets or sets the delivered quantity.</summary>
    public decimal InitialQuantity { get; set; }

    /// <summary>Gets or sets the consumed and invoiced quantity.</summary>
    public decimal ConsumedQuantity { get; set; }

    /// <summary>Gets or sets the returned quantity.</summary>
    public decimal ReturnedQuantity { get; set; }

    /// <summary>Gets or sets the quantity still open.</summary>
    public decimal RemainingQuantity { get; set; }

    /// <summary>Gets or sets the price agreed at delivery.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the tax rate.</summary>
    public decimal TaxRate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ConsignmentVocabulary.LotOpen;

    /// <summary>Gets or sets when the thirty day alert was sent.</summary>
    public DateTime? Notified30At { get; set; }

    /// <summary>Gets or sets when the seven day alert was sent.</summary>
    public DateTime? Notified7At { get; set; }

    /// <summary>Gets or sets when nothing was left.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets the version used to detect concurrent consumption.</summary>
    public int Revision { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
