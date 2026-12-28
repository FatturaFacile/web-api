// <copyright file="ListSupplierRegistryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Lists the supplier registry.</summary>
/// <param name="Filter">The filter.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListSupplierRegistryQuery(RegistryFilter Filter, int? Page, int? PerPage) : IRequest<RegistryPage>;
