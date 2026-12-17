// <copyright file="EightDDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>An 8D report.</summary>
public sealed record EightDDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the origin.</summary>
    public string Origin { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the discipline the report is at.</summary>
    public int CurrentDiscipline { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the team leader.</summary>
    public Guid? LeaderId { get; init; }

    /// <summary>Gets the target date.</summary>
    public DateOnly? TargetDate { get; init; }

    /// <summary>Gets a value indicating whether it is active past its target date.</summary>
    public bool IsOverdue { get; init; }

    /// <summary>Gets the team.</summary>
    public JsonElement? D1Team { get; init; }

    /// <summary>Gets the problem description.</summary>
    public JsonElement? D2Problem { get; init; }

    /// <summary>Gets the containment.</summary>
    public JsonElement? D3Containment { get; init; }

    /// <summary>Gets the root cause.</summary>
    public JsonElement? D4RootCause { get; init; }

    /// <summary>Gets the notes of D5.</summary>
    public string? D5Notes { get; init; }

    /// <summary>Gets the notes of D6.</summary>
    public string? D6Notes { get; init; }

    /// <summary>Gets the prevention list.</summary>
    public JsonElement? D7Prevention { get; init; }

    /// <summary>Gets the closure.</summary>
    public JsonElement? D8Closure { get; init; }

    /// <summary>Gets when the effectiveness was checked.</summary>
    public DateTime? EffectivenessVerifiedAt { get; init; }

    /// <summary>Gets the effectiveness result.</summary>
    public string? EffectivenessResult { get; init; }

    /// <summary>Gets the effectiveness notes.</summary>
    public string? EffectivenessNotes { get; init; }

    /// <summary>Gets who opened it.</summary>
    public Guid? OpenedBy { get; init; }

    /// <summary>Gets when it was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets when it was cancelled.</summary>
    public DateTime? CancelledAt { get; init; }

    /// <summary>Gets why it was cancelled.</summary>
    public string? CancelReason { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the number of actions.</summary>
    public int ActionsCount { get; init; }

    /// <summary>Gets the actions; absent in lists.</summary>
    public IReadOnlyList<EightDActionDto>? Actions { get; init; }

    /// <summary>Gets the linked non-conformities.</summary>
    public IReadOnlyList<EightDNcrDto> Ncrs { get; init; } = [];
}
