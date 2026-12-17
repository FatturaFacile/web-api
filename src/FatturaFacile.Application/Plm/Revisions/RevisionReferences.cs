// <copyright file="RevisionReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Checks that the referenced records belong to the company.</summary>
/// <param name="items">The items.</param>
/// <param name="revisions">The revisions.</param>
/// <param name="boms">The bills of materials.</param>
/// <param name="routings">The routings.</param>
public sealed class RevisionReferences(
    IRepository<ManufacturingItem> items,
    IRepository<ItemRevision> revisions,
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingRouting> routings)
{
    /// <summary>Checks the references of a form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="itemId">The item, on creation.</param>
    /// <param name="form">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, Guid? itemId, RevisionFields form, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return CheckCoreAsync(failures, itemId, form, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, Guid? itemId, RevisionFields form, CancellationToken cancellationToken)
    {
        if (itemId is { } item && !await items.AnyAsync(i => i.Id == item, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "mfg_item_id");
        }

        if (form.ParentRevisionId.Value is { } parent && !await revisions.AnyAsync(r => r.Id == parent, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "parent_revision_id");
        }

        if (form.MbomId.Value is { } bom && !await boms.AnyAsync(b => b.Id == bom, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "mbom_id");
        }

        if (form.RoutingId.Value is { } routing && !await routings.AnyAsync(r => r.Id == routing, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "routing_id");
        }
    }
}
