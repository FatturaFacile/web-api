// <copyright file="SbcCommissionStatementListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Commissions;

/// <summary>
/// Listing rules of the agent commission statement records: the grid columns and the order.
/// </summary>
public sealed class SbcCommissionStatementListing : ISbcListing<SbcCommissionStatement>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcCommissionStatement> Columns { get; } = new GridColumnMap<SbcCommissionStatement>()
        .Add("id", e => e.Id)
        .Add("statement_number", e => e.StatementNumber)
        .Add("agent_name", e => e.AgentName)
        .Add("agent_jurisdiction", e => e.AgentJurisdiction)
        .Add("accrual_basis", e => e.AccrualBasis)
        .Add("period_label", e => e.PeriodLabel)
        .Add("currency", e => e.Currency)
        .Add("commissionable_base", e => e.CommissionableBase)
        .Add("split_override_pct", e => e.SplitOverridePct)
        .Add("gross_commission_amount", e => e.GrossCommissionAmount)
        .Add("enasarco_company_amount", e => e.EnasarcoCompanyAmount)
        .Add("enasarco_agent_withholding", e => e.EnasarcoAgentWithholding)
        .Add("firr_accrual_amount", e => e.FirrAccrualAmount)
        .Add("net_payable_amount", e => e.NetPayableAmount)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcCommissionStatement> Order(IQueryable<SbcCommissionStatement> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
