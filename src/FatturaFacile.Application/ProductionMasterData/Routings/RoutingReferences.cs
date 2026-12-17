// <copyright file="RoutingReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Checks the records a routing form refers to.</summary>
/// <param name="items">The items.</param>
/// <param name="boms">The bills of materials.</param>
/// <param name="centers">The work centers.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="machines">The machines.</param>
public sealed class RoutingReferences(
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<Contact> contacts,
    IRepository<ManufacturingMachine> machines)
{
    /// <summary>Checks the references.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, RoutingFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckAsyncCoreAsync(failures, body, cancellationToken);
    }

    private async Task CheckAsyncCoreAsync(ICollection<ValidationFailure> failures, RoutingFields body, CancellationToken cancellationToken)
    {
        if (body.MfgItemId.Value is { } itemId && !await items.AnyAsync(i => i.Id == itemId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "mfg_item_id");
        }

        if (body.BomId.Value is { } bomId && !await boms.AnyAsync(b => b.Id == bomId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "bom_id");
        }

        var operations = body.Operations.Value ?? [];
        for (var index = 0; index < operations.Count; index++)
        {
            var line = operations[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"operations.{index}.");
            if (line.WorkCenterId.Value is { } centerId && !await centers.AnyAsync(c => c.Id == centerId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, prefix + "work_center_id");
            }

            if (line.MachineCenterId.Value is { } machineId)
            {
                var owner = line.WorkCenterId.Value;
                if (!await machines.AnyAsync(m => m.Id == machineId && m.WorkCenterId == owner, cancellationToken).ConfigureAwait(false))
                {
                    MasterDataRules.Invalid(failures, prefix + "machine_center_id");
                }
            }

            if (line.SubcontractorContactId.Value is { } contactId && !await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, prefix + "subcontractor_contact_id");
            }

            var alternates = (line.AlternateWorkCenterIds.Value ?? []).Select(a => Guid.TryParse(a, out var parsed) ? parsed : Guid.Empty).Distinct().ToList();
            if (alternates.Count > 0 && await centers.CountAsync(c => alternates.Contains(c.Id), cancellationToken).ConfigureAwait(false) != alternates.Count)
            {
                MasterDataRules.Invalid(failures, prefix + "alternate_work_center_ids");
            }
        }
    }
}
