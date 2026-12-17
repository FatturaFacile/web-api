// <copyright file="SubmitDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Submits a draft document for technical approval.</summary>
/// <param name="Id">The document.</param>
public sealed record SubmitDocumentCommand(Guid Id) : ICommand<DocumentDto>, ITransactionalRequest;
