// <copyright file="MrpPlannedOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>A planned order with the document it was converted into.</summary>
public sealed record MrpPlannedOrderDto
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string PlannedOrderNumber { get; init; } = string.Empty;

    /// <summary>Gets the run.</summary>
    public Guid MrpRunId { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the type.</summary>
    public string OrderType { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the part covering a shortfall.</summary>
    public decimal NetRequirement { get; init; }

    /// <summary>Gets the low-level code.</summary>
    public int BomLevel { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets the start date.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the bill of materials.</summary>
    public Guid? BomId { get; init; }

    /// <summary>Gets the routing.</summary>
    public Guid? RoutingId { get; init; }

    /// <summary>Gets the production order.</summary>
    public Guid? ConvertedOrderId { get; init; }

    /// <summary>Gets the procurement document type.</summary>
    public string? ProcurementDocumentType { get; init; }

    /// <summary>Gets the procurement document.</summary>
    public Guid? ProcurementDocumentId { get; init; }

    /// <summary>Gets when it was converted.</summary>
    public DateTime? ConvertedAt { get; init; }
}
