// <copyright file="GetPriceDiffQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Reads a report and its changes.</summary>
/// <param name="ReportId">The report id.</param>
/// <param name="OnlyAlerts">The only alerts.</param>
/// <param name="Promoted">The promoted.</param>
/// <param name="MinDelta">The min delta.</param>
/// <param name="Search">The search.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record GetPriceDiffQuery(Guid ReportId, bool OnlyAlerts, bool? Promoted, decimal? MinDelta, string? Search, int? Page, int? PerPage) : IRequest<PriceDiffDetailDto>;
