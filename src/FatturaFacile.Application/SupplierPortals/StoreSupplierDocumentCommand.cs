// <copyright file="StoreSupplierDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A buyer stores a document of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Document">The document.</param>
public sealed record StoreSupplierDocumentCommand(Guid SupplierId, DocumentContent Document) : IRequest<DocumentSubmissionDto>;
