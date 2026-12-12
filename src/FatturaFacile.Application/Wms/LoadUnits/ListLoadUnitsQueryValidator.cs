// <copyright file="ListLoadUnitsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Validates <see cref="ListLoadUnitsQuery"/> (the Laravel "EnterpriseFilterRequest" rules the listing uses).
/// </summary>
public sealed class ListLoadUnitsQueryValidator : AbstractValidator<ListLoadUnitsQuery>
{
    private const int StatusMaxLength = 20;
    private const int ContainerTypeMaxLength = 30;
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListLoadUnitsQueryValidator"/> class.
    /// </summary>
    public ListLoadUnitsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
            WmsRules.UuidFilter(failures, "bin_id", query.BinId);
            WmsRules.MaxLengthFilter(failures, "status", query.Status, StatusMaxLength);
            WmsRules.MaxLengthFilter(failures, "container_type", query.ContainerType, ContainerTypeMaxLength);
            WmsRules.MaxLengthFilter(failures, "search", query.Search, SearchMaxLength);
        });
    }
}
