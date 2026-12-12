// <copyright file="ListCartonTypesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Validates <see cref="ListCartonTypesQuery"/> (the "PickingFilterRequest" of the Laravel module).
/// </summary>
public sealed class ListCartonTypesQueryValidator : AbstractValidator<ListCartonTypesQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListCartonTypesQueryValidator"/> class.
    /// </summary>
    public ListCartonTypesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.BooleanFilter(failures, "is_active", query.IsActive);
            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }
}
