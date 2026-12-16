// <copyright file="ValuateAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Validates <see cref="ValuateAssetCommand"/> (Laravel "ValuateAssetRequest").</summary>
public sealed class ValuateAssetCommandValidator : AbstractValidator<ValuateAssetCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const int AppraiserLimit = 150;
    private const int ReasonLimit = 2000;

    /// <summary>Initializes a new instance of the <see cref="ValuateAssetCommandValidator"/> class.</summary>
    public ValuateAssetCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "valuation_type", command.ValuationType, Presence.Required, AssetLookups.ValuationTypes);
            AssetRules.RequiredDecimalPlaces(failures, "fair_value", command.FairValue, 2, 0m, MaxMoney);
            AssetRules.DecimalPlaces(failures, "value_in_use", command.ValueInUse, 2, 0m, MaxMoney);
            ContractRules.Text(failures, "appraiser_name", command.AppraiserName, Presence.Optional, AppraiserLimit);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, ReasonLimit);
        });
    }
}
