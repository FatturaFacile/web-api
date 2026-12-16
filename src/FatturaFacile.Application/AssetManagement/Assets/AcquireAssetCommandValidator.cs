// <copyright file="AcquireAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Validates <see cref="AcquireAssetCommand"/> (Laravel "AcquireAssetRequest").</summary>
public sealed class AcquireAssetCommandValidator : AbstractValidator<AcquireAssetCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;

    /// <summary>Initializes a new instance of the <see cref="AcquireAssetCommandValidator"/> class.</summary>
    /// <param name="lookups">The records the identifiers must belong to.</param>
    public AcquireAssetCommandValidator(AssetReferenceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "source_type", command.SourceType, Presence.Required, AssetLookups.AcquisitionSources);
            _ = ContractRules.Filled(failures, "source_id", command.SourceId, Presence.Required);
            _ = ContractRules.Filled(failures, "category_id", command.CategoryId, Presence.Required);
            ContractRules.Text(failures, "name", command.Name, Presence.Optional, 255);
            ContractRules.Text(failures, "serial_number", command.SerialNumber, Presence.Optional, 100);
            AssetRules.DecimalPlaces(failures, "salvage_value", command.SalvageValue, 2, 0m, MaxMoney);
            ClmValidation.Whole(failures, "useful_life_years", command.UsefulLifeYears, Presence.Optional, 1, 100);
            ContractRules.OneOf(failures, "fiscal_jurisdiction", command.FiscalJurisdiction, Presence.Optional, AssetLookups.Jurisdictions);
            ContractRules.Text(failures, "fiscal_sector_code", command.FiscalSectorCode, Presence.Optional, 40);
            ContractRules.OneOf(failures, "incentive_regime", command.IncentiveRegime, Presence.Optional, AssetLookups.IncentiveRegimes);
            AssetRules.DecimalPlaces(failures, "incentive_rate_percent", command.IncentiveRatePercent, 4, 0m, 500m);
            ClmValidation.Whole(failures, "incentive_installment_years", command.IncentiveInstallmentYears, Presence.Optional, 1, 20);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, cancellationToken));
    }
}
