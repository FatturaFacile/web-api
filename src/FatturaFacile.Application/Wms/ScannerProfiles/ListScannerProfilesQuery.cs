// <copyright file="ListScannerProfilesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Lists the scanner profiles ("GET /api/v1/wms/scanner-profiles").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and grid values.</param>
/// <param name="VendorDriver">Only the profiles of this driver.</param>
/// <param name="Search">Text found in the code or the name.</param>
public sealed record ListScannerProfilesQuery(GridRequest Grid, string? VendorDriver, string? Search) : IQuery<GridResult<ScannerProfileDto>>;
