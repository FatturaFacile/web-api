// <copyright file="GetEnterpriseOverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Overview;

/// <summary>
/// Validates <see cref="GetEnterpriseOverviewQuery"/>, worded like the Laravel "EnterpriseFilterRequest".
/// </summary>
public sealed class GetEnterpriseOverviewQueryValidator : AbstractValidator<GetEnterpriseOverviewQuery>
{
    /// <summary>The most days of the trend.</summary>
    public const int MaxDays = 31;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetEnterpriseOverviewQueryValidator"/> class.
    /// </summary>
    public GetEnterpriseOverviewQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.WarehouseId) && !Guid.TryParse(query.WarehouseId, out _))
            {
                ContractRules.Add(failures, "warehouse_id", "The warehouse id field must be a valid UUID.");
            }

            if (string.IsNullOrEmpty(query.Days))
            {
                return;
            }

            if (!int.TryParse(query.Days, NumberStyles.Integer, CultureInfo.InvariantCulture, out var days))
            {
                ContractRules.Add(failures, "days", "The days field must be an integer.");
            }
            else if (days < 1)
            {
                ContractRules.Add(failures, "days", "The days field must be at least 1.");
            }
            else if (days > MaxDays)
            {
                ContractRules.Add(failures, "days", "The days field must not be greater than 31.");
            }
        });
    }
}
