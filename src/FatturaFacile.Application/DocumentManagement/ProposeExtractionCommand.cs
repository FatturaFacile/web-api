// <copyright file="ProposeExtractionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Proposes the fields of the current version of a document from its text.</summary>
/// <param name="Id">The document.</param>
public sealed record ProposeExtractionCommand(Guid Id) : ICommand<DmsExtractionDto>, ITransactionalRequest;
