// <copyright file="ListCarrierServicesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Validates <see cref="ListCarrierServicesQuery"/> (the "EnterpriseFilterRequest" of the Laravel module).
/// </summary>
public sealed class ListCarrierServicesQueryValidator : AbstractValidator<ListCarrierServicesQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListCarrierServicesQueryValidator"/> class.
    /// </summary>
    public ListCarrierServicesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.ShippingCarrierId) && !Guid.TryParse(query.ShippingCarrierId, out _))
            {
                ContractRules.Add(failures, "shipping_carrier_id", "The shipping carrier id field must be a valid UUID.");
            }

            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }
}
