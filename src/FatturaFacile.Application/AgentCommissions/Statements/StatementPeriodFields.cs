// <copyright file="StatementPeriodFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// The fields a statement is drawn up from, shared by the preview and the generation.
/// </summary>
public abstract record StatementPeriodFields
{
    /// <summary>Gets the agent profile.</summary>
    public Optional<Guid?> AgentProfileId { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public Optional<DateOnly?> PeriodStart { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public Optional<DateOnly?> PeriodEnd { get; init; }

    /// <summary>Gets the kind of period; "custom" when absent. A preview validates it and ignores it.</summary>
    public Optional<string?> PeriodType { get; init; }
}
