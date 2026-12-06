// <copyright file="PostJournalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Posts a draft journal to the ledger (Laravel "JournalEntryController@post"): refused when the journal needs four-eyes approval or
/// is not a draft, when its period is closed or locked, or when its lines do not balance.
/// </summary>
/// <param name="Id">The journal.</param>
public sealed record PostJournalCommand(Guid Id) : ICommand<JournalDto>, ITransactionalRequest;
