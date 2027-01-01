// <copyright file="GetCatalogImportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Reads one import run.</summary>
/// <param name="Id">The id.</param>
public sealed record GetCatalogImportQuery(Guid Id) : IRequest<CatalogImportDto>;
