// <copyright file="UpdateMaintenancePlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Validates <see cref="UpdateMaintenancePlanCommand"/>.</summary>
public sealed class UpdateMaintenancePlanCommandValidator : AbstractValidator<UpdateMaintenancePlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateMaintenancePlanCommandValidator"/> class.</summary>
    /// <param name="assets">The assets.</param>
    /// <param name="classes">The asset classes.</param>
    /// <param name="plans">The plans.</param>
    public UpdateMaintenancePlanCommandValidator(IRepository<ManagedAsset> assets, IRepository<AssetClass> classes, IRepository<MaintenancePlan> plans)
    {
        this.Check((command, failures) => PlanRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) =>
            PlanRules.CheckReferencesAsync(failures, command, command.Id, assets, classes, plans, cancellationToken));
    }
}
