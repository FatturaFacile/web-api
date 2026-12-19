// <copyright file="PlaceLegalHoldCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Freezes a document: it cannot be changed or deleted until the hold is released.</summary>
/// <param name="Id">The document.</param>
/// <param name="Reason">Why the document is held.</param>
public sealed record PlaceLegalHoldCommand(Guid Id, string? Reason) : ICommand<DmsDocumentDto>, ITransactionalRequest;
