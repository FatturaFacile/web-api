// <copyright file="ListPickingWaveRulesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Validates <see cref="ListPickingWaveRulesQuery"/> (the Laravel "PickingFilterRequest" fields the list uses).
/// </summary>
public sealed class ListPickingWaveRulesQueryValidator : AbstractValidator<ListPickingWaveRulesQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListPickingWaveRulesQueryValidator"/> class.
    /// </summary>
    public ListPickingWaveRulesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.WarehouseId) && !Guid.TryParse(query.WarehouseId, out _))
            {
                ContractRules.Add(failures, "warehouse_id", "The warehouse id field must be a valid UUID.");
            }

            WmsRules.BooleanFilter(failures, "is_active", query.IsActive);
            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }
}
