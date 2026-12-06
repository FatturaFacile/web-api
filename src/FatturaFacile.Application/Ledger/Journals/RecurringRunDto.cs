// <copyright file="RecurringRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A run of a recurring journal as the API returns it.
/// </summary>
/// <param name="RunDate">The due date of the run.</param>
/// <param name="JournalEntryId">The journal that was posted.</param>
public sealed record RecurringRunDto(string RunDate, Guid JournalEntryId);
