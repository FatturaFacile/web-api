// <copyright file="QualityEightDContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>The content of the disciplines of an 8D report; absent fields stay as they are.</summary>
public abstract record QualityEightDContent
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the lead owner.</summary>
    public Optional<Guid?> LeadOwnerId { get; init; }

    /// <summary>Gets the team members.</summary>
    public Optional<IReadOnlyList<Guid>?> TeamMemberIds { get; init; }

    /// <summary>Gets the 5W2H answers.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> ProblemDescription { get; init; }

    /// <summary>Gets the five whys chain.</summary>
    public Optional<IReadOnlyList<QualityEightDFiveWhy>?> FiveWhys { get; init; }

    /// <summary>Gets the Ishikawa causes by category.</summary>
    public Optional<IReadOnlyDictionary<string, IReadOnlyList<string>>?> Ishikawa { get; init; }

    /// <summary>Gets the root cause summary.</summary>
    public Optional<string?> RootCauseSummary { get; init; }

    /// <summary>Gets the escape point.</summary>
    public Optional<string?> EscapePoint { get; init; }

    /// <summary>Gets the implementation notes.</summary>
    public Optional<string?> ImplementationNotes { get; init; }

    /// <summary>Gets the validation notes.</summary>
    public Optional<string?> ValidationNotes { get; init; }

    /// <summary>Gets the systemic updates.</summary>
    public Optional<string?> SystemicNotes { get; init; }

    /// <summary>Gets the effectiveness check date.</summary>
    public Optional<DateOnly?> EffectivenessCheckDate { get; init; }
}
