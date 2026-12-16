// <copyright file="CapitalizeAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Validates <see cref="CapitalizeAssetCommand"/> (Laravel "CapitalizeAssetRequest").</summary>
public sealed class CapitalizeAssetCommandValidator : AbstractValidator<CapitalizeAssetCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;

    /// <summary>Initializes a new instance of the <see cref="CapitalizeAssetCommandValidator"/> class.</summary>
    public CapitalizeAssetCommandValidator()
    {
        this.Check((command, failures) =>
        {
            AssetRules.DecimalPlaces(failures, "capitalized_cost", command.CapitalizedCost, 2, 0m, MaxMoney);
            AssetRules.DecimalPlaces(failures, "salvage_value", command.SalvageValue, 2, 0m, MaxMoney);
            ClmValidation.NotBefore(failures, "in_service_date", command.InServiceDate.Value, command.CapitalizationDate.Value, "capitalization_date");
            ContractRules.OneOf(failures, "depreciation_method", command.DepreciationMethod, Presence.Optional, AssetLookups.CapitalizationMethods);
            ContractRules.OneOf(failures, "pro_rata_convention", command.ProRataConvention, Presence.Optional, AssetLookups.ProRataConventions);
            ClmValidation.Whole(failures, "useful_life_years", command.UsefulLifeYears, Presence.Optional, 1, 100);
        });
    }
}
