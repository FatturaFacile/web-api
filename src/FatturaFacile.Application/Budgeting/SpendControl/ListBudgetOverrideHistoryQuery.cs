// <copyright file="ListBudgetOverrideHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Audit;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>The audit trail of an override.</summary>
/// <param name="Id">The override.</param>
/// <param name="Grid">The paging.</param>
public sealed record ListBudgetOverrideHistoryQuery(Guid Id, GridRequest Grid) : IQuery<GridResult<BudgetAuditEventDto>>;
