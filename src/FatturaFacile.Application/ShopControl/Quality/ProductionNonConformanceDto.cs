// <copyright file="ProductionNonConformanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>A non-conformance of production.</summary>
public sealed record ProductionNonConformanceDto
{
    /// <summary>Gets the non-conformance.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string NcNumber { get; init; } = string.Empty;

    /// <summary>Gets the failed inspection.</summary>
    public Guid? QualityInspectionId { get; init; }

    /// <summary>Gets the production order.</summary>
    public Guid? ProductionOrderId { get; init; }

    /// <summary>Gets the operation.</summary>
    public Guid? ProductionOrderOperationId { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid? MfgItemId { get; init; }

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the kind of defect.</summary>
    public string DefectType { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the affected quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the disposition.</summary>
    public string Disposition { get; init; } = string.Empty;

    /// <summary>Gets the corrective action.</summary>
    public string? CorrectiveAction { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets who raised it.</summary>
    public Guid? ReportedBy { get; init; }

    /// <summary>Gets who closed it.</summary>
    public Guid? ResolvedBy { get; init; }

    /// <summary>Gets when it was closed.</summary>
    public DateTime? ResolvedAt { get; init; }

    /// <summary>Gets when it was raised.</summary>
    public DateTime? CreatedAt { get; init; }
}
