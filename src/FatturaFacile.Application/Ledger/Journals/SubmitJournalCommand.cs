// <copyright file="SubmitJournalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Sends a draft journal to approval (Laravel "JournalEntryController@submit"): it becomes pending approval and can be posted only by a
/// person other than its author and submitter.
/// </summary>
/// <param name="Id">The journal.</param>
public sealed record SubmitJournalCommand(Guid Id) : ICommand<JournalDto>, ITransactionalRequest;
