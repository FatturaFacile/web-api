// <copyright file="SaveEightDDisciplineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Saves the data of one discipline; only the fields of that discipline are read.</summary>
public sealed record SaveEightDDisciplineCommand : ICommand<EightDDto>, ITransactionalRequest
{
    /// <summary>Gets the report.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the discipline (1 to 8).</summary>
    public int Discipline { get; init; }

    /// <summary>Gets the team leader (D1).</summary>
    public Optional<Guid?> LeaderId { get; init; }

    /// <summary>Gets the team members (D1).</summary>
    public IReadOnlyList<EightDTeamMember> Members { get; init; } = [];

    /// <summary>Gets the answers of the problem description (D2).</summary>
    public IReadOnlyDictionary<string, string?> Answers { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets the containment steps (D3).</summary>
    public IReadOnlyList<EightDContainmentStep> Steps { get; init; } = [];

    /// <summary>Gets a value indicating whether the containment was verified (D3).</summary>
    public Optional<bool?> EffectivenessVerified { get; init; }

    /// <summary>Gets when the containment was verified (D3).</summary>
    public Optional<DateOnly?> VerifiedAt { get; init; }

    /// <summary>Gets the why chain (D4).</summary>
    public IReadOnlyList<string> WhyChain { get; init; } = [];

    /// <summary>Gets the causes by Ishikawa category (D4).</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Ishikawa { get; init; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

    /// <summary>Gets the escape point (D4).</summary>
    public Optional<string?> EscapePoint { get; init; }

    /// <summary>Gets the notes (D5, D6).</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the prevention measures (D7).</summary>
    public IReadOnlyList<EightDPreventionItem> Items { get; init; } = [];

    /// <summary>Gets the recognition notes (D8).</summary>
    public Optional<string?> RecognitionNotes { get; init; }
}
