// <copyright file="AttachComponentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Components;

/// <summary>Validates <see cref="AttachComponentCommand"/> (Laravel "AttachComponentRequest").</summary>
public sealed class AttachComponentCommandValidator : AbstractValidator<AttachComponentCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const int NameLimit = 150;
    private const int CodeLimit = 60;
    private const int SerialLimit = 100;
    private const int MaxLifeMonths = 1200;

    /// <summary>Initializes a new instance of the <see cref="AttachComponentCommandValidator"/> class.</summary>
    /// <param name="assets">The assets.</param>
    public AttachComponentCommandValidator(IRepository<ManagedAsset> assets)
    {
        ArgumentNullException.ThrowIfNull(assets);
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Required, NameLimit);
            ContractRules.Text(failures, "component_code", command.ComponentCode, Presence.Optional, CodeLimit);
            ContractRules.Text(failures, "serial_number", command.SerialNumber, Presence.Optional, SerialLimit);
            AssetRules.DecimalPlaces(failures, "cost_allocation", command.CostAllocation, 2, 0m, MaxMoney);
            ClmValidation.Whole(failures, "useful_life_months", command.UsefulLifeMonths, Presence.Optional, 1, MaxLifeMonths);
            ContractRules.OneOf(failures, "condition", command.Condition, Presence.Optional, AssetLookups.Conditions);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.ComponentAssetId.Value is { } component && !await assets.AnyAsync(a => a.Id == component, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "component_asset_id", "The selected component asset id is invalid.");
            }
        });
    }
}
