// <copyright file="WipValuationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>A valuation line.</summary>
public sealed record WipValuationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the month.</summary>
    public int PeriodMonth { get; init; }

    /// <summary>Gets the accounting standard.</summary>
    public string AccountingStandard { get; init; } = string.Empty;

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the label of the item.</summary>
    public string? ProductLabel { get; init; }

    /// <summary>Gets the kind of item.</summary>
    public string ItemType { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the degree of completion.</summary>
    public decimal CompletionPercentage { get; init; }

    /// <summary>Gets the direct cost.</summary>
    public decimal DirectCostComponent { get; init; }

    /// <summary>Gets the capitalized overhead.</summary>
    public decimal IndirectIndustrialOverheadComponent { get; init; }

    /// <summary>Gets the idle capacity cost left out.</summary>
    public decimal ExcludedSubActivityCost { get; init; }

    /// <summary>Gets the administrative and commercial cost left out.</summary>
    public decimal ExcludedAdminCommercialCost { get; init; }

    /// <summary>Gets the value per unit.</summary>
    public decimal UnitValuation { get; init; }

    /// <summary>Gets the value of the line.</summary>
    public decimal TotalValuation { get; init; }

    /// <summary>Gets when the line was exported.</summary>
    public DateTime? ExportedAt { get; init; }
}
