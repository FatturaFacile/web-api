// <copyright file="ScheduledJournalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The outcome of a scheduled run as the API returns it.
/// </summary>
/// <param name="AsOf">The day the run went up to.</param>
/// <param name="Recurring">The recurring journals that were posted and the failures.</param>
/// <param name="Reversals">The automatic reversals that were posted and the failures.</param>
public sealed record ScheduledJournalsDto(string AsOf, RecurringRunResult Recurring, ReversalRunResult Reversals);
