// <copyright file="QualityEightDDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>An 8D investigation as the quality module shows it; the record is the 8D report of quality maintenance.</summary>
public sealed record QualityEightDDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the status: open, in_progress, closed or cancelled.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the current discipline, d1 to d8.</summary>
    public string CurrentDiscipline { get; init; } = string.Empty;

    /// <summary>Gets the lead owner.</summary>
    public Guid? LeadOwnerId { get; init; }

    /// <summary>Gets the team members.</summary>
    public IReadOnlyList<Guid> TeamMemberIds { get; init; } = [];

    /// <summary>Gets the 5W2H problem description.</summary>
    public JsonElement ProblemDescription { get; init; }

    /// <summary>Gets the five whys chain.</summary>
    public IReadOnlyList<QualityEightDFiveWhy> FiveWhys { get; init; } = [];

    /// <summary>Gets the Ishikawa causes by category.</summary>
    public JsonElement Ishikawa { get; init; }

    /// <summary>Gets the root cause summary.</summary>
    public string? RootCauseSummary { get; init; }

    /// <summary>Gets the escape point.</summary>
    public string? EscapePoint { get; init; }

    /// <summary>Gets the implementation notes.</summary>
    public string? ImplementationNotes { get; init; }

    /// <summary>Gets the validation notes.</summary>
    public string? ValidationNotes { get; init; }

    /// <summary>Gets the systemic updates.</summary>
    public string? SystemicNotes { get; init; }

    /// <summary>Gets the date of the planned effectiveness check.</summary>
    public DateOnly? EffectivenessCheckDate { get; init; }

    /// <summary>Gets the verification outcome: pending, effective or not_effective.</summary>
    public string VerificationOutcome { get; init; } = string.Empty;

    /// <summary>Gets the verification notes.</summary>
    public string? VerificationNotes { get; init; }

    /// <summary>Gets who signed the report off.</summary>
    public Guid? SignedOffBy { get; init; }

    /// <summary>Gets the sign-off time.</summary>
    public DateTime? SignedOffAt { get; init; }

    /// <summary>Gets the closing time.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the investigated non-conformities.</summary>
    public IReadOnlyList<QualityEightDNcrDto> Ncrs { get; init; } = [];

    /// <summary>Gets the tasks.</summary>
    public IReadOnlyList<QualityEightDActionDto> Actions { get; init; } = [];

    /// <summary>Gets the opening time.</summary>
    public DateTime? CreatedAt { get; init; }
}
