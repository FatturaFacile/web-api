// <copyright file="ReleaseLegalHoldCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lifts the legal hold of a document.</summary>
/// <param name="Id">The document.</param>
public sealed record ReleaseLegalHoldCommand(Guid Id) : ICommand<DmsDocumentDto>, ITransactionalRequest;
