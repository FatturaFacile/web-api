// <copyright file="ChangeOrderReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Checks that the referenced records belong to the company.</summary>
/// <param name="items">The items.</param>
/// <param name="boms">The bills of materials.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The company.</param>
public sealed class ChangeOrderReferences(
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants)
{
    /// <summary>Checks the references of a form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="form">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, ChangeOrderFields form, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return CheckCoreAsync(failures, form, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, ChangeOrderFields form, CancellationToken cancellationToken)
    {
        var approvers = form.Approvers.Value ?? [];
        for (var index = 0; index < approvers.Count; index++)
        {
            if (Guid.TryParse(approvers[index], out var userId)
                && (tenants.TenantId is not { } tenantId
                    || (await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false)).All(m => m.IsSuspended)))
            {
                MasterDataRules.Invalid(failures, string.Create(CultureInfo.InvariantCulture, $"approvers.{index}"));
            }
        }

        var lines = form.AffectedItems.Value ?? [];
        for (var index = 0; index < lines.Count; index++)
        {
            if (lines[index].MfgItemId.Value is { } itemId && !await items.AnyAsync(i => i.Id == itemId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, string.Create(CultureInfo.InvariantCulture, $"affected_items.{index}.mfg_item_id"));
            }
        }

        var bills = form.AffectedBoms.Value ?? [];
        for (var index = 0; index < bills.Count; index++)
        {
            if (bills[index].BomId.Value is { } bomId && !await boms.AnyAsync(b => b.Id == bomId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, string.Create(CultureInfo.InvariantCulture, $"affected_boms.{index}.bom_id"));
            }
        }
    }
}
