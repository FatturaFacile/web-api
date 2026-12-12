// <copyright file="ScannerProfileGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// The columns of the scanner profile grid.
/// </summary>
public static class ScannerProfileGridColumns
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<ScannerProfile> Map { get; } = new GridColumnMap<ScannerProfile>()
        .Add("id", p => p.Id)
        .Add("code", p => p.Code)
        .Add("name", p => p.Name)
        .Add("vendor_driver", p => p.VendorDriver)
        .Add("is_default", p => p.IsDefault)
        .Add("is_active", p => p.IsActive)
        .Add("created_at", p => p.CreatedAt);
}
