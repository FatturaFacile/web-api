// <copyright file="ListFiscalDevicesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Validates the filters of the devices.</summary>
public sealed class ListFiscalDevicesQueryValidator : AbstractValidator<ListFiscalDevicesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListFiscalDevicesQueryValidator"/> class.</summary>
    public ListFiscalDevicesQueryValidator()
    {
        _ = RuleFor(q => q.CountryCode).Must(v => v is null || FiscalCountries.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("country_code");
        _ = RuleFor(q => q.Status).Must(v => v is null || FiscalDeviceStatuses.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("status");
        _ = RuleFor(q => q.Search).MaximumLength(100).OverridePropertyName("q");
        _ = RuleFor(q => q.Page).GreaterThan(0).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100).OverridePropertyName("per_page");
    }
}
