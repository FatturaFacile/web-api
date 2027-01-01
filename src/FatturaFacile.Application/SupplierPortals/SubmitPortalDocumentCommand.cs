// <copyright file="SubmitPortalDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A supplier submits a document.</summary>
/// <param name="Bearer">The session token.</param>
/// <param name="Document">The document.</param>
/// <param name="Client">The request origin.</param>
public sealed record SubmitPortalDocumentCommand(string? Bearer, DocumentContent Document, SupplierPortalClient Client) : IRequest<DocumentSubmissionDto>;
