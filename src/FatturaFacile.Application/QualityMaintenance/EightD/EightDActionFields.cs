// <copyright file="EightDActionFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>The editable fields of an 8D action.</summary>
public abstract record EightDActionFields
{
    /// <summary>Gets the report.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the assignee.</summary>
    public Optional<Guid?> AssigneeId { get; init; }

    /// <summary>Gets the target date.</summary>
    public Optional<DateOnly?> TargetDate { get; init; }

    /// <summary>Gets the evidence document.</summary>
    public Optional<Guid?> EvidenceDocumentId { get; init; }

    /// <summary>Gets the evidence notes.</summary>
    public Optional<string?> EvidenceNotes { get; init; }
}
