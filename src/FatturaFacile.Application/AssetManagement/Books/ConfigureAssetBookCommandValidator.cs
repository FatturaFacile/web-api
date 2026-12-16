// <copyright file="ConfigureAssetBookCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.AssetManagement.Books;

/// <summary>Validates <see cref="ConfigureAssetBookCommand"/> (Laravel "ConfigureAssetBookRequest").</summary>
public sealed class ConfigureAssetBookCommandValidator : AbstractValidator<ConfigureAssetBookCommand>
{
    private const decimal MaxRate = 100m;
    private const decimal MaxFactor = 10m;
    private const decimal MaxMemoria = 1_000_000m;
    private const int MaxLifeMonths = 1200;

    /// <summary>Initializes a new instance of the <see cref="ConfigureAssetBookCommandValidator"/> class.</summary>
    /// <param name="rates">The fiscal depreciation rates.</param>
    public ConfigureAssetBookCommandValidator(IRepository<FiscalDepreciationRate> rates)
    {
        ArgumentNullException.ThrowIfNull(rates);
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "fiscal_regime", command.FiscalRegime, Presence.Optional, AssetLookups.FiscalRegimes);
            ContractRules.OneOf(failures, "depreciation_method", command.DepreciationMethod, Presence.Optional, AssetLookups.BookMethods);
            AssetRules.DecimalPlaces(failures, "rate_percent", command.RatePercent, 4, 0m, MaxRate, minExclusive: true);
            ClmValidation.Whole(failures, "useful_life_months", command.UsefulLifeMonths, Presence.Optional, 1, MaxLifeMonths);
            AssetRules.DecimalPlaces(failures, "declining_balance_factor", command.DecliningBalanceFactor, 4, 0m, MaxFactor, minExclusive: true);
            ContractRules.OneOf(failures, "pro_rata_convention", command.ProRataConvention, Presence.Optional, AssetLookups.ProRataConventions);
            AssetRules.DecimalPlaces(failures, "pro_memoria_value", command.ProMemoriaValue, 2, 0m, MaxMemoria);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.FiscalRateId.Value is { } rate && !await rates.AnyAsync(r => r.Id == rate, cancellationToken).ConfigureAwait(false))
            {
                failures.Add(new ValidationFailure("fiscal_rate_id", "The selected fiscal rate id is invalid."));
            }
        });
    }
}
