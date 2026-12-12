// <copyright file="ListSlottingRulesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Validates <see cref="ListSlottingRulesQuery"/>, worded like the Laravel "SlottingRuleController::index".
/// </summary>
public sealed class ListSlottingRulesQueryValidator : AbstractValidator<ListSlottingRulesQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListSlottingRulesQueryValidator"/> class.
    /// </summary>
    public ListSlottingRulesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.WarehouseId) && !Guid.TryParse(query.WarehouseId, out _))
            {
                ContractRules.Add(failures, "warehouse_id", "The warehouse id field must be a valid UUID.");
            }

            if (!string.IsNullOrEmpty(query.AbcClass) && !WmsAbcClasses.All.Contains(query.AbcClass, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "abc_class", "The selected abc class is invalid.");
            }

            WmsRules.BooleanFilter(failures, "is_active", query.IsActive);
            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }
}
