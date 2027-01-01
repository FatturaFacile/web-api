// <copyright file="GetOriginDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Reads one proof of origin.</summary>
/// <param name="Id">The id.</param>
public sealed record GetOriginDocumentQuery(Guid Id) : IRequest<OriginDocumentDto>;
