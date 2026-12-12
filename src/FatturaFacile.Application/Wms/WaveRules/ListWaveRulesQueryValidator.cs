// <copyright file="ListWaveRulesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Validates <see cref="ListWaveRulesQuery"/>, worded like the Laravel "WaveRuleController::index".
/// </summary>
public sealed class ListWaveRulesQueryValidator : AbstractValidator<ListWaveRulesQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListWaveRulesQueryValidator"/> class.
    /// </summary>
    public ListWaveRulesQueryValidator()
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
