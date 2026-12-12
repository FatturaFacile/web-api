// <copyright file="ListScannerProfilesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Validates the filters of <see cref="ListScannerProfilesQuery"/>.
/// </summary>
public sealed class ListScannerProfilesQueryValidator : AbstractValidator<ListScannerProfilesQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListScannerProfilesQueryValidator"/> class.
    /// </summary>
    public ListScannerProfilesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.VendorDriver) && !WmsScannerDrivers.All.Contains(query.VendorDriver, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "vendor_driver", "The selected vendor driver is invalid.");
            }

            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }
}
