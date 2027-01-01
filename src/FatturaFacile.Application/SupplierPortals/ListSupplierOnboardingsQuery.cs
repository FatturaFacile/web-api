// <copyright file="ListSupplierOnboardingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lists portal onboardings.</summary>
/// <param name="Status">The status.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Country">The country.</param>
/// <param name="Search">Part of the supplier name.</param>
public sealed record ListSupplierOnboardingsQuery(string? Status, int? Page, int? PerPage, string? Country = null, string? Search = null) : IRequest<GridPagedResult<SupplierPortalOnboardingDto>>;
