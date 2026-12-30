// <copyright file="DangerousGoodsDispatchGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Refuses to dispatch a delivery note that loads goods which must not travel together (ADR 7.5.2).</summary>
/// <param name="service">The delivery note evaluation.</param>
public sealed class DangerousGoodsDispatchGuard(DeliveryNoteAdrService service) : IDeliveryNoteDispatchGuard
{
    /// <inheritdoc/>
    public async Task EnsureDispatchableAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        var result = await service.EvaluateAsync(note, summary: null, language: null, cancellationToken).ConfigureAwait(false);
        if (result.Blocked)
        {
            throw DangerousGoodsErrors.Rule("dg_mixed_loading_prohibited");
        }
    }
}
