// <copyright file="RevisionFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>The fields of the revision forms; a field that was not sent keeps its value.</summary>
public abstract record RevisionFields
{
    /// <summary>Gets the label.</summary>
    public Optional<string?> Revision { get; init; }

    /// <summary>Gets the parent revision.</summary>
    public Optional<Guid?> ParentRevisionId { get; init; }

    /// <summary>Gets the engineering part number.</summary>
    public Optional<string?> EngineeringPartNumber { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the lifecycle state.</summary>
    public Optional<string?> LifecycleState { get; init; }

    /// <summary>Gets the engineering bill of materials.</summary>
    public Optional<JsonElement?> EbomStructureJson { get; init; }

    /// <summary>Gets the manufacturing bill of materials.</summary>
    public Optional<Guid?> MbomId { get; init; }

    /// <summary>Gets the routing.</summary>
    public Optional<Guid?> RoutingId { get; init; }

    /// <summary>Gets the CAD drawings.</summary>
    public Optional<JsonElement?> CadDrawingPdfAndStepFileIds { get; init; }

    /// <summary>Gets the RoHS and REACH flag.</summary>
    public Optional<bool?> RohsAndReachCompliant { get; init; }

    /// <summary>Gets the conflict minerals flag.</summary>
    public Optional<bool?> ConflictMineralsCompliant { get; init; }

    /// <summary>Gets the technical file reference.</summary>
    public Optional<string?> TechnicalFileRef { get; init; }

    /// <summary>Gets the change summary.</summary>
    public Optional<string?> ChangeSummary { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> EffectiveFrom { get; init; }
}
