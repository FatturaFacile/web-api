// <copyright file="ListCommissionStatementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Lists the commission statements, latest period first ("GET /api/v1/invoicing/commission-statements"): every statement for a
/// manager, the own ones for the other members.
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Status">The exact status filter.</param>
/// <param name="SalesRepresentativeId">Restricts the statements to a representative.</param>
public sealed record ListCommissionStatementsQuery(GridRequest Grid, string? Status = null, Guid? SalesRepresentativeId = null)
    : IQuery<GridResult<CommissionStatementDto>>;
