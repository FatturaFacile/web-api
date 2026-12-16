// <copyright file="CreateMaintenancePlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Validates <see cref="CreateMaintenancePlanCommand"/>.</summary>
public sealed class CreateMaintenancePlanCommandValidator : AbstractValidator<CreateMaintenancePlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateMaintenancePlanCommandValidator"/> class.</summary>
    /// <param name="assets">The assets.</param>
    /// <param name="classes">The asset classes.</param>
    /// <param name="plans">The plans.</param>
    public CreateMaintenancePlanCommandValidator(IRepository<ManagedAsset> assets, IRepository<AssetClass> classes, IRepository<MaintenancePlan> plans)
    {
        this.Check((command, failures) => PlanRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) =>
            PlanRules.CheckReferencesAsync(failures, command, planId: null, assets, classes, plans, cancellationToken));
    }
}
