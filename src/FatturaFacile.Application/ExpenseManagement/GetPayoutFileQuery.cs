// <copyright file="GetPayoutFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Expenses;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Downloads the file of a payout (finance).</summary>
/// <param name="ReportId">The report.</param>
/// <param name="PayoutId">The payout.</param>
public sealed record GetPayoutFileQuery(Guid ReportId, Guid PayoutId) : IRequest<ExpenseReceiptFile>;
