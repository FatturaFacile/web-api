// <copyright file="PackingPrintTextReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Reads the captions of the packing documents from the translation store ("wms.print.*").
/// </summary>
/// <param name="translator">The translations.</param>
public sealed class PackingPrintTextReader(ITranslator translator)
{
    /// <summary>Reads the captions in the language of the request.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The captions; English when a key has no translation.</returns>
    public async Task<PackingPrintTexts> ReadAsync(CancellationToken cancellationToken) =>
        new(
            await TextAsync("packing_list", "Packing list", cancellationToken).ConfigureAwait(false),
            await TextAsync("customer", "Customer", cancellationToken).ConfigureAwait(false),
            await TextAsync("delivery_note", "Delivery note", cancellationToken).ConfigureAwait(false),
            await TextAsync("total_weight", "Total weight", cancellationToken).ConfigureAwait(false),
            await TextAsync("parcel", "Parcel", cancellationToken).ConfigureAwait(false),
            await TextAsync("item", "Item", cancellationToken).ConfigureAwait(false),
            await TextAsync("lot", "Lot", cancellationToken).ConfigureAwait(false),
            await TextAsync("quantity", "Quantity", cancellationToken).ConfigureAwait(false),
            await TextAsync("weight", "Weight", cancellationToken).ConfigureAwait(false),
            await TextAsync("order", "Order", cancellationToken).ConfigureAwait(false),
            await TextAsync("wave", "Wave", cancellationToken).ConfigureAwait(false),
            await TextAsync("tracking", "Tracking", cancellationToken).ConfigureAwait(false));

    private async Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("wms.print." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback;
}
