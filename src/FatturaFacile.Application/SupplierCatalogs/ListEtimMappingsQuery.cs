// <copyright file="ListEtimMappingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Lists the ETIM mappings.</summary>
/// <param name="Search">The search.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListEtimMappingsQuery(string? Search, int? Page, int? PerPage) : IRequest<GridPagedResult<EtimMappingDto>>;
