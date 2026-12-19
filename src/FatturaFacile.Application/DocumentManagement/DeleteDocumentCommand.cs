// <copyright file="DeleteDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Deletes a document with its versions; a legal hold or a running retention period prevents it.</summary>
/// <param name="Id">The document.</param>
public sealed record DeleteDocumentCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
