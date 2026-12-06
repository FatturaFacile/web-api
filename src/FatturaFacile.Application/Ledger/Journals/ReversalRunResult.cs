// <copyright file="ReversalRunResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The outcome of the automatic reversals that are due (Laravel "ScheduledReversalService::processDue").
/// </summary>
/// <param name="Reversed">The reversal entries that were posted.</param>
/// <param name="Failed">The journals that could not be reversed, with the reason.</param>
public sealed record ReversalRunResult(IReadOnlyList<Guid> Reversed, IReadOnlyList<ReversalRunFailure> Failed);
