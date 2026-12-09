// <copyright file="RecordPpeInspectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Records an inspection and applies it to the item.
/// </summary>
public sealed record RecordPpeInspectionCommand : ICommand<PpeInspectionDto>, ITransactionalRequest
{
    /// <summary>Gets the item.</summary>
    public Guid PpeId { get; init; }

    /// <summary>Gets the kind.</summary>
    public string? InspectionType { get; init; }

    /// <summary>Gets the result.</summary>
    public string? Outcome { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly? InspectedOn { get; init; }

    /// <summary>Gets the inspector.</summary>
    public string? InspectorName { get; init; }

    /// <summary>Gets the license number.</summary>
    public string? InspectorLicenseNumber { get; init; }

    /// <summary>Gets the signature image.</summary>
    public string? Signature { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the checklist.</summary>
    public IReadOnlyList<ChecklistItemInput>? Checklist { get; init; }

    /// <summary>Gets the next due date.</summary>
    public DateOnly? NextDueDate { get; init; }
}
