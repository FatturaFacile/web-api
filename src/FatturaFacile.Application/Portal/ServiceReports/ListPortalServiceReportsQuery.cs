// <copyright file="ListPortalServiceReportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Portal.ServiceReports;

/// <summary>
/// Lists portal-visible service reports via a customer portal magic-link token.
/// </summary>
/// <param name="Token">The magic-link token.</param>
/// <param name="Grid">The grid query parameters.</param>
public sealed record ListPortalServiceReportsQuery(string Token, GridRequest Grid)
    : IRequest<GridResult<PortalServiceReportDto>>;
