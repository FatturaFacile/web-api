// <copyright file="DangerousGoodsDispatchGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Stops a delivery note that loads together goods the ADR forbids to mix (ADR 7.5.2), and records the ADR data of the ones that leave.</summary>
/// <param name="service">The delivery note rules.</param>
/// <param name="profiles">The dangerous goods data of the products.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DangerousGoodsDispatchGuard(DeliveryNoteAdrService service, IRepository<ProductDangerousProfile> profiles, IUnitOfWork unitOfWork)
    : IDeliveryNoteDispatchGuard
{
    /// <inheritdoc/>
    public Task EnsureDispatchableAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(note);
        return EnsureCoreAsync(note, cancellationToken);
    }

    private async Task EnsureCoreAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        if (!await profiles.AnyAsync(p => p.IsDangerousGood, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        // A note raised and issued by one command (sales order, quote) still holds its lines in memory: they are stored, in the same
        // transaction, before they are read.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var summary = await service.FindSummaryAsync(note.Id, cancellationToken).ConfigureAwait(false);
        var result = await service.EvaluateAsync(note, summary, language: null, cancellationToken).ConfigureAwait(false);
        if (result.Blocked)
        {
            throw DangerousGoodsErrors.Rule("dg_mixed_loading_prohibited");
        }

        if (result.HasDangerousGoods)
        {
            await service.RecordAsync(note.Id, summary, result, cancellationToken).ConfigureAwait(false);
        }
    }
}
