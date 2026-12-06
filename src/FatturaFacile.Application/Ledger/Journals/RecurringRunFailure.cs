// <copyright file="RecurringRunFailure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A recurring journal that could not run (a closed period, an inactive account).
/// </summary>
/// <param name="RecurringJournalId">The template.</param>
/// <param name="Message">The reason.</param>
public sealed record RecurringRunFailure(Guid RecurringJournalId, string Message);
