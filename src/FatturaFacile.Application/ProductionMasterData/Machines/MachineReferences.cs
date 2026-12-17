// <copyright file="MachineReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>The records a machine refers to.</summary>
/// <param name="machines">The machines.</param>
/// <param name="centers">The work centers.</param>
/// <param name="assets">The fixed assets.</param>
/// <param name="plans">The maintenance plans.</param>
public sealed class MachineReferences(
    IRepository<ManufacturingMachine> machines,
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<ManagedAsset> assets,
    IRepository<MaintenancePlan> plans)
{
    /// <summary>Checks the code and the referenced records.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="id">The machine being changed, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, MachineFields body, Guid? id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CheckCoreAsync(failures, body, id, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, MachineFields body, Guid? id, CancellationToken cancellationToken)
    {
        if (body.MachineCode.Value is { } code && await machines.AnyAsync(m => m.MachineCode == code && m.Id != id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "machine_code", "The machine code has already been taken.");
        }

        if (body.WorkCenterId.Value is { } centerId && !await centers.AnyAsync(c => c.Id == centerId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "work_center_id");
        }

        if (body.AssetId.Value is { } assetId && !await assets.AnyAsync(a => a.Id == assetId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "asset_id");
        }

        if (body.MaintenanceScheduleId.Value is { } planId && !await plans.AnyAsync(p => p.Id == planId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "maintenance_schedule_id");
        }

    }
}
