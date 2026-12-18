// <copyright file="ExpenseListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>The grid columns of expense reports.</summary>
public static class ExpenseListing
{
    /// <summary>Gets the columns of expense reports.</summary>
    public static GridColumnMap<PrjExpenseReport> Reports { get; } = new GridColumnMap<PrjExpenseReport>()
        .Add("id", x => x.Id)
        .Add("title", x => x.Title)
        .Add("period_start", x => x.PeriodStart)
        .Add("period_end", x => x.PeriodEnd)
        .Add("currency", x => x.Currency)
        .Add("total_amount", x => x.TotalAmount)
        .Add("status", x => x.Status);
}
