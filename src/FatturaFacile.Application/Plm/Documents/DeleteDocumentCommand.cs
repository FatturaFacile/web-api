// <copyright file="DeleteDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Deletes a document that was never approved.</summary>
/// <param name="Id">The document.</param>
public sealed record DeleteDocumentCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
