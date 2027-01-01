// <copyright file="GetSupplierDocumentFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The file of a document.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetSupplierDocumentFileQuery(Guid Id) : IRequest<SupplierDocumentFile>;
