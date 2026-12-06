// <copyright file="RecurringRunResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The outcome of the run of every recurring journal that is due (Laravel "RecurringJournalService::runDue").
/// </summary>
/// <param name="Posted">The journals that were posted.</param>
/// <param name="Failed">The templates that could not run, with the reason.</param>
public sealed record RecurringRunResult(IReadOnlyList<Guid> Posted, IReadOnlyList<RecurringRunFailure> Failed);
