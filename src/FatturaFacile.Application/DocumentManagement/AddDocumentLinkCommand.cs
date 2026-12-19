// <copyright file="AddDocumentLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Links a document to another record.</summary>
/// <param name="Id">The document.</param>
/// <param name="LinkableType">The type of the record.</param>
/// <param name="LinkableId">The record.</param>
public sealed record AddDocumentLinkCommand(Guid Id, string? LinkableType, Guid? LinkableId) : ICommand<DmsDocumentDto>, ITransactionalRequest;
