// <copyright file="ObsoleteDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Retires an approved document.</summary>
/// <param name="Id">The document.</param>
public sealed record ObsoleteDocumentCommand(Guid Id) : ICommand<DocumentDto>, ITransactionalRequest;
