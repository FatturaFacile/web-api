// <copyright file="CreateQmcPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Validates <see cref="CreateQmcPlanCommand"/>.</summary>
public sealed class CreateQmcPlanCommandValidator : AbstractValidator<CreateQmcPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateQmcPlanCommandValidator"/> class.</summary>
    /// <param name="assets">The assets.</param>
    /// <param name="plans">The plans.</param>
    public CreateQmcPlanCommandValidator(IRepository<ManagedAsset> assets, IRepository<MaintenancePlan> plans)
    {
        this.Check((command, failures) =>
        {
            QmcPlanRules.Check(failures, command, creating: true);
            ContractRules.Text(failures, "plan_code", command.PlanCode, Presence.Optional, 60);
            _ = ContractRules.Filled(failures, "asset_id", command.AssetId, Presence.Required);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.AssetId.Value is { } asset && !await assets.AnyAsync(x => x.Id == asset, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "asset_id", "The selected asset id is invalid.");
            }

            if (command.PlanCode.Value is { Length: > 0 } code && await plans.AnyAsync(x => x.PlanCode == code, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "plan_code", "The plan code has already been taken.");
            }
        });
    }
}
