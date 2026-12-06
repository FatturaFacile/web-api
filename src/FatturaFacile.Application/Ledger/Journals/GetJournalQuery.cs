// <copyright file="GetJournalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Gets a journal with its lines (Laravel "JournalEntryController@show").
/// </summary>
/// <param name="Id">The journal.</param>
public sealed record GetJournalQuery(Guid Id) : IQuery<JournalDto>;
