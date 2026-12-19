// <copyright file="RemoveDocumentLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Removes the link between a document and another record.</summary>
/// <param name="Id">The document.</param>
/// <param name="LinkId">The link.</param>
public sealed record RemoveDocumentLinkCommand(Guid Id, Guid LinkId) : ICommand<Unit>, ITransactionalRequest;
