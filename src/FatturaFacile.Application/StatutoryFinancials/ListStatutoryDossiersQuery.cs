// <copyright file="ListStatutoryDossiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Lists the dossiers, newest first.</summary>
/// <param name="Grid">The paging, sorting and filters.</param>
/// <param name="Status">The status.</param>
/// <param name="Standard">The accounting standard.</param>
/// <param name="FiscalYearId">The fiscal year identifier as sent.</param>
/// <param name="PerPage">The page size as sent.</param>
public sealed record ListStatutoryDossiersQuery(GridRequest Grid, string? Status, string? Standard, string? FiscalYearId, string? PerPage)
    : IQuery<GridResult<DossierSummaryDto>>;
