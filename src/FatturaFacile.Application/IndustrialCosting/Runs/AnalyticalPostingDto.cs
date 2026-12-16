// <copyright file="AnalyticalPostingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>An extra-accounting double entry of a run.</summary>
/// <param name="Sequence">The position.</param>
/// <param name="Date">The last day of the period.</param>
/// <param name="Kind">The kind of posting.</param>
/// <param name="Debit">The debit side.</param>
/// <param name="Credit">The credit side.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Description">The description.</param>
public sealed record AnalyticalPostingDto(int Sequence, DateOnly Date, string Kind, PostingSideDto Debit, PostingSideDto Credit, decimal Amount, string Description);
