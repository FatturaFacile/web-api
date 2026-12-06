// <copyright file="CommissionStatementListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Listing rules of the commission statements: the grid columns.
/// </summary>
public static class CommissionStatementListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SalesCommissionStatement> Columns { get; } = new GridColumnMap<SalesCommissionStatement>()
        .Add("id", s => s.Id)
        .Add("sales_representative_id", s => s.SalesRepresentativeId)
        .Add("period_start", s => s.PeriodStart)
        .Add("period_end", s => s.PeriodEnd)
        .Add("currency", s => s.Currency)
        .Add("total_base", s => s.TotalBase)
        .Add("total_commission", s => s.TotalCommission)
        .Add("status", s => s.Status)
        .Add("approved_at", s => s.ApprovedAt)
        .Add("paid_at", s => s.PaidAt)
        .Add("ledger_status", s => s.LedgerStatus)
        .Add("created_at", s => s.CreatedAt);
}
