// <copyright file="LimitRequestGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>The grid columns of the credit limit requests.</summary>
public static class LimitRequestGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CreditLimitRequest> Map { get; } = new GridColumnMap<CreditLimitRequest>()
        .Add("id", e => e.Id)
        .Add("customer_id", e => e.CustomerId)
        .Add("requested_limit", e => e.RequestedLimit)
        .Add("approved_limit", e => e.ApprovedLimit)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);
}
