// <copyright file="ListCardTransactionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Lists the corporate card statement lines, latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The reconciliation status to narrow to; empty for every status.</param>
/// <param name="CardAccountId">The card to narrow to.</param>
public sealed record ListCardTransactionsQuery(GridRequest Grid, string? Status, Guid? CardAccountId) : IRequest<GridResult<ExpenseCardTransactionDto>>;
