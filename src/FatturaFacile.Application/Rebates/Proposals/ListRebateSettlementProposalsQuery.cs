// <copyright file="ListRebateSettlementProposalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Lists the settlement proposals, the latest first ("GET /api/v1/rebates/settlement-proposals").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and the "grid_values" mode.</param>
/// <param name="AgreementId">The agreement to keep, as sent.</param>
/// <param name="Status">The status to keep, as sent.</param>
public sealed record ListRebateSettlementProposalsQuery(GridRequest Grid, string? AgreementId, string? Status) : IQuery<GridResult<RebateSettlementDto>>;
