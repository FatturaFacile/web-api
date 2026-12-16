// <copyright file="CreateWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Validates <see cref="CreateWorkOrderCommand"/> (Laravel "StoreMaintenanceWorkOrderRequest").</summary>
public sealed class CreateWorkOrderCommandValidator : AbstractValidator<CreateWorkOrderCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const int DescriptionLimit = 5000;

    /// <summary>Initializes a new instance of the <see cref="CreateWorkOrderCommandValidator"/> class.</summary>
    /// <param name="assets">The assets.</param>
    /// <param name="plans">The plans.</param>
    /// <param name="memberships">The memberships of the company.</param>
    /// <param name="tenants">The tenant of the request.</param>
    public CreateWorkOrderCommandValidator(
        IRepository<ManagedAsset> assets,
        IRepository<MaintenancePlan> plans,
        IRepository<TenantMembership> memberships,
        ITenantProvider tenants)
    {
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(plans);
        ArgumentNullException.ThrowIfNull(memberships);
        ArgumentNullException.ThrowIfNull(tenants);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "asset_id", command.AssetId, Presence.Required);
            ContractRules.OneOf(failures, "maintenance_type", command.MaintenanceType, Presence.Optional, MaintenanceLookups.WorkOrderTypes);
            ContractRules.OneOf(failures, "priority", command.Priority, Presence.Optional, MaintenanceLookups.Priorities);
            ContractRules.Text(failures, "problem_description", command.ProblemDescription, Presence.Optional, DescriptionLimit);
            AssetRules.DecimalPlaces(failures, "estimated_cost", command.EstimatedCost, 2, 0m, MaxMoney);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.AssetId.Value is { } asset && !await assets.AnyAsync(a => a.Id == asset, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "asset_id", "The selected asset id is invalid.");
            }

            // A plan of another asset would be moved to its next date by the completion of this order.
            if (command.PlanId.Value is { } plan
                && !await plans.AnyAsync(p => p.Id == plan && (p.AssetId == null || p.AssetId == command.AssetId.Value), cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "plan_id", "The selected plan id is invalid.");
            }

            if (command.AssignedTechnicianId.Value is { } user
                && !(tenants.TenantId is { } tenantId && await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == user, cancellationToken).ConfigureAwait(false)))
            {
                ContractRules.Add(failures, "assigned_technician_id", "The selected assigned technician id is invalid.");
            }
        });
    }
}
