// <copyright file="RegisterContractGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// The columns of the contract register grid (the names of the legacy union query).
/// </summary>
public static class RegisterContractGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<SupplierContract> Map { get; } = new GridColumnMap<SupplierContract>()
        .Add("id", c => c.Id)
        .Add("contract_number", c => c.ContractNumber)
        .Add("title", c => c.Title)
        .Add("counterparty_id", c => c.SupplierId)
        .Add("start_date", c => c.StartsAt)
        .Add("end_date", c => c.EndsAt)
        .Add("contract_value", c => c.TotalCommittedAmount)
        .Add("status", c => c.Status)
        .Add("auto_renew", c => c.AutoRenew)
        .Add("notice_period_days", c => c.NoticePeriodDays)
        .Add("renewal_term_months", c => c.RenewalTermMonths)
        .Add("alert_days_before", c => c.AlertDaysBefore)
        .Add("notice_deadline", c => c.NoticeDeadline)
        .Add("notice_given_at", c => c.NoticeGivenAt);
}
