// <copyright file="GetScanOverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Validates <see cref="GetScanOverviewQuery"/>.
/// </summary>
public sealed class GetScanOverviewQueryValidator : AbstractValidator<GetScanOverviewQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetScanOverviewQueryValidator"/> class.</summary>
    public GetScanOverviewQueryValidator()
    {
        this.Check((query, failures) => WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId));
    }
}
