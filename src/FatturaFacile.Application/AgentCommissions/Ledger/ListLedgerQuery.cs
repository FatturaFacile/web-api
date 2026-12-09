// <copyright file="ListLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Lists the ledger entries of a selection with their totals; a blank filter is ignored.
/// </summary>
/// <param name="AgentProfileId">Only this agent profile.</param>
/// <param name="Status">Only this status (any text, like the PHP filter).</param>
/// <param name="AccrualBasis">Only this accrual basis.</param>
/// <param name="From">Only entries accrued on or after this day, "yyyy-MM-dd".</param>
/// <param name="To">Only entries accrued on or before this day, "yyyy-MM-dd".</param>
/// <param name="Search">Only entries whose invoice number contains this text.</param>
/// <param name="PerPage">The page size, 1 to 200; 25 when blank.</param>
/// <param name="Page">The page; the first when blank or not a positive whole number.</param>
public sealed record ListLedgerQuery(
    string? AgentProfileId,
    string? Status,
    string? AccrualBasis,
    string? From,
    string? To,
    string? Search,
    string? PerPage,
    string? Page) : IRequest<LedgerPageDto>;
