// <copyright file="DeleteJournalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Removes a manual adjustment.</summary>
/// <param name="JournalId">The journal.</param>
public sealed record DeleteJournalCommand(Guid JournalId)
    : ICommand<bool>, ITransactionalRequest;
