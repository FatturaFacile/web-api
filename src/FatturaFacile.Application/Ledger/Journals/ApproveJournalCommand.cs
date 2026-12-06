// <copyright file="ApproveJournalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Approves a journal waiting for approval and posts it (Laravel "JournalEntryController@approve"): the approver must be another
/// person than the author and the submitter.
/// </summary>
/// <param name="Id">The journal.</param>
public sealed record ApproveJournalCommand(Guid Id) : ICommand<JournalDto>, ITransactionalRequest;
