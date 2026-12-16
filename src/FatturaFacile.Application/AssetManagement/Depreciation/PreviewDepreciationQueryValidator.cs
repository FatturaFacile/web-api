// <copyright file="PreviewDepreciationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>Validates <see cref="PreviewDepreciationQuery"/> (Laravel "DepreciationPreviewRequest").</summary>
public sealed class PreviewDepreciationQueryValidator : AbstractValidator<PreviewDepreciationQuery>
{
    private const decimal MaxUnits = 9_999_999_999_999.99m;
    private const int MaxPeriods = 600;

    /// <summary>Initializes a new instance of the <see cref="PreviewDepreciationQueryValidator"/> class.</summary>
    public PreviewDepreciationQueryValidator()
    {
        this.Check((query, failures) =>
        {
            ContractRules.OneOf(failures, "ledger_type", query.LedgerType, Presence.Optional, AssetLedgers.Accepted);
            ContractRules.OneOf(failures, "period_type", query.PeriodType, Presence.Optional, AssetLookups.PeriodTypes);
            if (Text(query.Periods) is { } periods)
            {
                if (!int.TryParse(periods, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var count))
                {
                    ContractRules.Add(failures, "periods", "The periods field must be an integer.");
                }
                else if (count is < 1 or > MaxPeriods)
                {
                    ContractRules.Add(failures, "periods", $"The periods field must be between 1 and {MaxPeriods.ToString(CultureInfo.InvariantCulture)}.");
                }
            }

            if (Text(query.UnitsPerPeriod) is { } units)
            {
                if (!decimal.TryParse(units, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount))
                {
                    ContractRules.Add(failures, "units_per_period", "The units per period field must be a number.");
                }
                else if (Math.Round(amount, 2, MidpointRounding.AwayFromZero) != amount)
                {
                    ContractRules.Add(failures, "units_per_period", "The units per period field must have 0-2 decimal places.");
                }
                else if (amount is < 0m or > MaxUnits)
                {
                    ContractRules.Add(failures, "units_per_period", $"The units per period field must be between 0 and {MaxUnits.ToString(CultureInfo.InvariantCulture)}.");
                }
            }
        });
    }

    private static string? Text(Optional<string?> value) => string.IsNullOrWhiteSpace(value.Value) ? null : value.Value.Trim();
}
