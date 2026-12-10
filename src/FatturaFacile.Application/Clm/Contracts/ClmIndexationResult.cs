// <copyright file="ClmIndexationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// The outcome of an indexation.
/// </summary>
/// <param name="OldValue">The value before the indexation.</param>
/// <param name="NewValue">The value after the indexation.</param>
/// <param name="AppliedPercentage">The percentage that was applied (zero when nothing changed).</param>
public sealed record ClmIndexationResult(decimal OldValue, decimal NewValue, decimal AppliedPercentage);
