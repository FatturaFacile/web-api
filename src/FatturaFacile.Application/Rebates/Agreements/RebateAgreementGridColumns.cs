// <copyright file="RebateAgreementGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// The columns of the rebate agreements grid.
/// </summary>
public static class RebateAgreementGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<RebateAgreement> Map { get; } = new GridColumnMap<RebateAgreement>()
        .Add("id", a => a.Id)
        .Add("code", a => a.Code)
        .Add("name", a => a.Name)
        .Add("direction", a => a.Direction)
        .Add("contact_id", a => a.ContactId)
        .Add("tier_mode", a => a.TierMode)
        .Add("starts_on", a => a.StartsOn)
        .Add("ends_on", a => a.EndsOn)
        .Add("currency", a => a.Currency)
        .Add("status", a => a.Status)
        .Add("rebate_type", a => a.RebateType)
        .Add("accrual_frequency", a => a.AccrualFrequency)
        .Add("version", a => a.Version)
        .Add("created_at", a => a.CreatedAt);
}
