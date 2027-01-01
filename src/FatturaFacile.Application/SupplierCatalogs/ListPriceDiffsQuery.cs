// <copyright file="ListPriceDiffsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Lists the price change reports, newest first.</summary>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="OnlyAlerts">The only alerts.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListPriceDiffsQuery(Guid? SupplierId, bool OnlyAlerts, int? Page, int? PerPage) : IRequest<GridPagedResult<PriceDiffReportDto>>;
