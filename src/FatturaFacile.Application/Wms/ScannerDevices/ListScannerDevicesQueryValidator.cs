// <copyright file="ListScannerDevicesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Validates the filters of <see cref="ListScannerDevicesQuery"/>.
/// </summary>
public sealed class ListScannerDevicesQueryValidator : AbstractValidator<ListScannerDevicesQuery>
{
    private const int SearchMaxLength = 100;
    private const int StatusMaxLength = 20;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListScannerDevicesQueryValidator"/> class.
    /// </summary>
    public ListScannerDevicesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.WarehouseId) && !Guid.TryParse(query.WarehouseId, out _))
            {
                ContractRules.Add(failures, "warehouse_id", "The warehouse id field must be a valid UUID.");
            }

            if (!string.IsNullOrEmpty(query.VendorDriver) && !WmsScannerDrivers.All.Contains(query.VendorDriver, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "vendor_driver", "The selected vendor driver is invalid.");
            }

            if (query.Status is { Length: > StatusMaxLength })
            {
                ContractRules.Add(failures, "status", "The status field must not be greater than 20 characters.");
            }

            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }
}
