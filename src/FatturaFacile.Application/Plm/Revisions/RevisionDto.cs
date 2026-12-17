// <copyright file="RevisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>A revision of a manufacturing item.</summary>
public sealed record RevisionDto
{
    /// <summary>Gets the revision.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item summary.</summary>
    public RevisionItemDto? Item { get; init; }

    /// <summary>Gets the label.</summary>
    public string Revision { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the lifecycle state.</summary>
    public string LifecycleState { get; init; } = string.Empty;

    /// <summary>Gets the parent revision.</summary>
    public Guid? ParentRevisionId { get; init; }

    /// <summary>Gets the engineering part number.</summary>
    public string? EngineeringPartNumber { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the engineering bill of materials.</summary>
    public JsonElement? EbomStructureJson { get; init; }

    /// <summary>Gets the manufacturing bill of materials.</summary>
    public Guid? MbomId { get; init; }

    /// <summary>Gets the routing.</summary>
    public Guid? RoutingId { get; init; }

    /// <summary>Gets the CAD drawings.</summary>
    public JsonElement CadDrawingPdfAndStepFileIds { get; init; }

    /// <summary>Gets a value indicating whether RoHS and REACH are met.</summary>
    public bool RohsAndReachCompliant { get; init; }

    /// <summary>Gets a value indicating whether the conflict minerals rules are met.</summary>
    public bool ConflictMineralsCompliant { get; init; }

    /// <summary>Gets the technical file.</summary>
    public string? TechnicalFileRef { get; init; }

    /// <summary>Gets the regulatory data.</summary>
    public JsonElement? RegulatoryMetadataJson { get; init; }

    /// <summary>Gets a value indicating whether drawings are marked obsolete.</summary>
    public bool MesDrawingObsoleteWatermark { get; init; }

    /// <summary>Gets the replacing revision.</summary>
    public Guid? SupersededByRevisionId { get; init; }

    /// <summary>Gets the change summary.</summary>
    public string? ChangeSummary { get; init; }

    /// <summary>Gets the change order.</summary>
    public Guid? ChangeOrderId { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? EffectiveFrom { get; init; }

    /// <summary>Gets the release time.</summary>
    public DateTime? ReleasedAt { get; init; }

    /// <summary>Gets the retirement time.</summary>
    public DateTime? ObsoletedAt { get; init; }
}
