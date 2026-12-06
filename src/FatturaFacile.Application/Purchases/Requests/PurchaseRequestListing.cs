// <copyright file="PurchaseRequestListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.Requests;

/// <summary>
/// Listing rules of the purchase requests: the grid columns.
/// </summary>
public static class PurchaseRequestListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<PurchaseRequest> Columns { get; } = new GridColumnMap<PurchaseRequest>()
        .Add("id", r => r.Id)
        .Add("tenant_id", r => r.TenantId)
        .Add("user_id", r => r.UserId)
        .Add("request_number", r => r.RequestNumber)
        .Add("department", r => r.Department)
        .Add("status", r => r.Status)
        .Add("total_estimated", r => r.TotalEstimated)
        .Add("requested_date", r => r.RequestedDate)
        .Add("notes", r => r.Notes)
        .Add("created_at", r => r.CreatedAt)
        .Add("updated_at", r => r.UpdatedAt);
}
