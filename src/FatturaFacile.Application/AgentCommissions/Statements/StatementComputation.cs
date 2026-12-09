// <copyright file="StatementComputation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// What a statement of an agent for a period would contain.
/// </summary>
/// <param name="Lines">The lines, by invoice date and number.</param>
/// <param name="Summary">The totals and the fiscal figures.</param>
public sealed record StatementComputation(IReadOnlyList<StatementDraftLine> Lines, StatementSummary Summary);
