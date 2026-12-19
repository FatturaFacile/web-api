// <copyright file="CancelCheckOutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Releases the lock of a document without a new version; the holder and the managers can.</summary>
/// <param name="Id">The document.</param>
public sealed record CancelCheckOutCommand(Guid Id) : ICommand<DmsDocumentDto>, ITransactionalRequest;
