// <copyright file="IssuePenaltyNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>Issues a draft debit note.</summary>
/// <param name="Id">The note.</param>
public sealed record IssuePenaltyNoteCommand(Guid Id) : ICommand<PenaltyNoteDto>, ITransactionalRequest;
