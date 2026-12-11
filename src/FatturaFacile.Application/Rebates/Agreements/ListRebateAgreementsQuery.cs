// <copyright file="ListRebateAgreementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Lists the rebate agreements, the latest start first, filtered by direction, status, contact and search (Laravel
/// "AgreementController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="Direction">The direction ("sales" or "purchase").</param>
/// <param name="Status">The status.</param>
/// <param name="ContactId">The customer or supplier, as sent.</param>
/// <param name="Search">Part of the code or the name.</param>
public sealed record ListRebateAgreementsQuery(GridRequest Grid, string? Direction, string? Status, string? ContactId, string? Search)
    : IQuery<GridResult<RebateAgreementDto>>;
