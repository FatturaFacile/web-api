// <copyright file="AlertEvaluationSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The outcome of an evaluation round.</summary>
/// <param name="Evaluated">The rules with data.</param>
/// <param name="Opened">The incidents opened.</param>
/// <param name="Resolved">The incidents resolved.</param>
/// <param name="Reminders">The reminders sent.</param>
/// <param name="Skipped">The rules without data.</param>
public sealed record AlertEvaluationSummary(int Evaluated, int Opened, int Resolved, int Reminders, int Skipped);
