// <copyright file="GetCatalogItemQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Reads one article.</summary>
/// <param name="Id">The id.</param>
public sealed record GetCatalogItemQuery(Guid Id) : IRequest<CatalogItemDetailDto>;
