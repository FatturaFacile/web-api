// <copyright file="RfqLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A line of an RFQ to create or to replace (an element of the "lines" of the Laravel RFQ requests).
/// </summary>
public sealed record RfqLineInput
{
    /// <summary>
    /// Gets the requisition line the RFQ line stands for.
    /// </summary>
    public Guid? SourceRequisitionLineId { get; init; }

    /// <summary>
    /// Gets the item.
    /// </summary>
    public Guid? ItemId { get; init; }

    /// <summary>
    /// Gets the custom item code.
    /// </summary>
    public string? CustomItemCode { get; init; }

    /// <summary>
    /// Gets the internal SKU.
    /// </summary>
    public string? InternalSku { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the technical specifications.
    /// </summary>
    public string? TechnicalSpecifications { get; init; }

    /// <summary>
    /// Gets the quantity.
    /// </summary>
    public decimal? Quantity { get; init; }

    /// <summary>
    /// Gets the unit of measure ("unit_of_measure", else "uom").
    /// </summary>
    public string? Uom { get; init; }

    /// <summary>
    /// Gets the target unit price.
    /// </summary>
    public decimal? TargetUnitPrice { get; init; }

    /// <summary>
    /// Gets the requested delivery day ("requested_delivery_date", else "required_by_date").
    /// </summary>
    public DateOnly? RequestedDeliveryDate { get; init; }
}
