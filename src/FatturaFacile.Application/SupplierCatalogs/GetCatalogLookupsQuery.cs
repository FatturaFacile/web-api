// <copyright file="GetCatalogLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Reads the vocabularies of the module.</summary>
public sealed record GetCatalogLookupsQuery : IRequest<CatalogLookupsDto>;
