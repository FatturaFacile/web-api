// <copyright file="ListVlmDevicesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Validates the filters of <see cref="ListVlmDevicesQuery"/>.
/// </summary>
public sealed class ListVlmDevicesQueryValidator : AbstractValidator<ListVlmDevicesQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListVlmDevicesQueryValidator"/> class.
    /// </summary>
    public ListVlmDevicesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
            WmsRules.ChoiceFilter(failures, "vendor", query.Vendor, WmsVlmVendors.All);
            WmsRules.ChoiceFilter(failures, "status", query.Status, WmsVlmDeviceStatuses.All);
            WmsRules.BooleanFilter(failures, "is_active", query.IsActive);
            WmsRules.MaxLengthFilter(failures, "search", query.Search, SearchMaxLength);
        });
    }
}
