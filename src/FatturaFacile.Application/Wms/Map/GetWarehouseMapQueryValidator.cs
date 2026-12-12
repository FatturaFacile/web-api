// <copyright file="GetWarehouseMapQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// Validates <see cref="GetWarehouseMapQuery"/>, worded like the Laravel "EnterpriseFilterRequest".
/// </summary>
public sealed class GetWarehouseMapQueryValidator : AbstractValidator<GetWarehouseMapQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetWarehouseMapQueryValidator"/> class.
    /// </summary>
    public GetWarehouseMapQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Metric) && !WarehouseMapMetrics.All.Contains(query.Metric, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "metric", "The selected metric is invalid.");
            }
        });
    }
}
