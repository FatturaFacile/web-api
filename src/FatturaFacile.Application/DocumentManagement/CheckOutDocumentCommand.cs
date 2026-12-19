// <copyright file="CheckOutDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Locks a document for editing by the caller.</summary>
/// <param name="Id">The document.</param>
/// <param name="Note">The note shown to the others.</param>
/// <param name="ExpiresInMinutes">How long the lock lasts, from 5 minutes to a week; empty uses 8 hours.</param>
public sealed record CheckOutDocumentCommand(Guid Id, string? Note, int? ExpiresInMinutes) : ICommand<DmsDocumentDto>, ITransactionalRequest;
