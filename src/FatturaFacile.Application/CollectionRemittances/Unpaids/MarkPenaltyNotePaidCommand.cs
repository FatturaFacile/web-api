// <copyright file="MarkPenaltyNotePaidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>Marks an issued debit note as recovered.</summary>
/// <param name="Id">The note.</param>
public sealed record MarkPenaltyNotePaidCommand(Guid Id) : ICommand<PenaltyNoteDto>, ITransactionalRequest;
