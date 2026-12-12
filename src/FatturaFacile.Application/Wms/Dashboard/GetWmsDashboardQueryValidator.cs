// <copyright file="GetWmsDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Validates <see cref="GetWmsDashboardQuery"/>, worded like the Laravel "DashboardController::summary".
/// </summary>
public sealed class GetWmsDashboardQueryValidator : AbstractValidator<GetWmsDashboardQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetWmsDashboardQueryValidator"/> class.
    /// </summary>
    public GetWmsDashboardQueryValidator()
    {
        this.Check((query, failures) =>
        {
            CheckRange(failures, "days", query.Days, 1, 90);
            CheckRange(failures, "operating_hours", query.OperatingHours, 1, 24);
            if (!string.IsNullOrEmpty(query.WarehouseId) && !Guid.TryParse(query.WarehouseId, out _))
            {
                ContractRules.Add(failures, "warehouse_id", "The warehouse id field must be a valid UUID.");
            }
        });
    }

    private static void CheckRange(ICollection<ValidationFailure> failures, string field, string? value, int min, int max)
    {
        if (string.IsNullOrEmpty(value))
        {
            return;
        }

        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be an integer.");
        }
        else if (number < min)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be at least {min.ToString(CultureInfo.InvariantCulture)}.");
        }
        else if (number > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}
