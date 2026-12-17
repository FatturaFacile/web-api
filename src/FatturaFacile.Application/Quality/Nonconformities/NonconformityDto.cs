// <copyright file="NonconformityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Analyses;
using FatturaFacile.Application.Quality.Evidence;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>A non-conformity; the actions and the events are filled by the detail only.</summary>
public sealed record NonconformityDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the source.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the detection day.</summary>
    public DateOnly DetectedAt { get; init; }

    /// <summary>Gets who detected it.</summary>
    public Guid? DetectedBy { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid? OwnerId { get; init; }

    /// <summary>Gets the business partner.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the manufacturing non-conformance.</summary>
    public Guid? MfgNonConformanceId { get; init; }

    /// <summary>Gets the audit finding.</summary>
    public Guid? AuditFindingId { get; init; }

    /// <summary>Gets the immediate action.</summary>
    public string? ContainmentAction { get; init; }

    /// <summary>Gets the root cause.</summary>
    public string? RootCause { get; init; }

    /// <summary>Gets when it was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets who closed it.</summary>
    public Guid? ClosedBy { get; init; }

    /// <summary>Gets the closure notes.</summary>
    public string? ClosureNotes { get; init; }

    /// <summary>Gets the priority.</summary>
    public string Priority { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public string? Department { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets a value indicating whether the due date passed while still open.</summary>
    public bool IsOverdue { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the stock lot.</summary>
    public Guid? StockLotId { get; init; }

    /// <summary>Gets the lot number.</summary>
    public string? LotNumber { get; init; }

    /// <summary>Gets the purchase order.</summary>
    public Guid? PurchaseOrderId { get; init; }

    /// <summary>Gets the sales order.</summary>
    public Guid? SalesOrderId { get; init; }

    /// <summary>Gets the production order.</summary>
    public Guid? ProductionOrderId { get; init; }

    /// <summary>Gets the inspection plan.</summary>
    public Guid? InspectionPlanId { get; init; }

    /// <summary>Gets the affected quantity.</summary>
    public decimal? AffectedQuantity { get; init; }

    /// <summary>Gets the blocked quantity.</summary>
    public decimal? BlockedQuantity { get; init; }

    /// <summary>Gets the containment type.</summary>
    public string? ContainmentType { get; init; }

    /// <summary>Gets when the containment was carried out.</summary>
    public DateTime? ContainmentCompletedAt { get; init; }

    /// <summary>Gets the cost of non-quality.</summary>
    public decimal? NonQualityCost { get; init; }

    /// <summary>Gets the currency of the cost.</summary>
    public string? CostCurrency { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change instant.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the corrective and preventive actions.</summary>
    public IReadOnlyList<CapaActionDto>? CapaActions { get; init; }

    /// <summary>Gets the activity timeline.</summary>
    public IReadOnlyList<NonconformityEventDto>? Events { get; init; }

    /// <summary>Gets the root cause analyses, on the detail only.</summary>
    public IReadOnlyList<RcaAnalysisDto>? RcaAnalyses { get; init; }

    /// <summary>Gets the evidence, latest first (filled in the detail only).</summary>
    public IReadOnlyList<EvidenceDto>? Evidence { get; init; }
}
