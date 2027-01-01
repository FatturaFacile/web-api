// <copyright file="GetOriginDocumentFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Reads the file of a proof.</summary>
/// <param name="Id">The id.</param>
public sealed record GetOriginDocumentFileQuery(Guid Id) : IRequest<OriginDocumentFileDto>;
