// <copyright file="TenantAccessRequestGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// The columns of the access request grid that can be sorted, filtered and grouped.
/// </summary>
public static class TenantAccessRequestGridColumns
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<TenantAccessRequest> Map { get; } = new GridColumnMap<TenantAccessRequest>()
        .Add("id", r => r.Id)
        .Add("status", r => r.Status)
        .Add("requested_company_name", r => r.RequestedCompanyName)
        .Add("requested_tax_id", r => r.RequestedTaxId)
        .Add("requested_country", r => r.RequestedCountry)
        .Add("decided_at", r => r.DecidedAt)
        .Add("created_at", r => r.CreatedAt);
}
