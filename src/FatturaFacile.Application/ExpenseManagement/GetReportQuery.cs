// <copyright file="GetReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Shows an expense report with its lines, allowances, history and payouts.</summary>
/// <param name="Id">The report.</param>
public sealed record GetReportQuery(Guid Id) : IRequest<ExpenseClaimDto>;
