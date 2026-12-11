// <copyright file="WarrantyClaimGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// The columns of the warranty claim list a grid request can sort and filter by.
/// </summary>
public static class WarrantyClaimGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<WarrantyClaim> Map { get; } = new GridColumnMap<WarrantyClaim>()
        .Add("id", c => c.Id)
        .Add("claim_number", c => c.ClaimNumber)
        .Add("warranty_id", c => c.WarrantyId)
        .Add("rma_id", c => c.RmaId)
        .Add("claim_date", c => c.ClaimDate)
        .Add("status", c => c.Status)
        .Add("is_valid", c => c.IsValid)
        .Add("created_at", c => c.CreatedAt);
}
