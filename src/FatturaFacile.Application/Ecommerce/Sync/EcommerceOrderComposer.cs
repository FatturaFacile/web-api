// <copyright file="EcommerceOrderComposer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Builds the lines and the note of the sales order that a shop order becomes. The texts are translated.
/// </summary>
/// <param name="resolver">The resolver of the products.</param>
/// <param name="translator">The translator.</param>
public sealed class EcommerceOrderComposer(EcommerceProductResolver resolver, ITranslator translator)
{
    /// <summary>Builds the lines of the sales order.</summary>
    /// <param name="channelId">The channel.</param>
    /// <param name="remote">The shop order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines and the number of lines of a shop product that matched no product of the ERP.</returns>
    public Task<(IReadOnlyList<SalesOrderLineInput> Lines, int Unresolved)> LinesAsync(Guid channelId, RemoteOrder remote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(remote);
        return LinesCoreAsync(channelId, remote, cancellationToken);
    }

    /// <summary>Builds the note of the sales order.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="remote">The shop order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The note.</returns>
    public Task<string> NoteAsync(EcommerceChannel channel, RemoteOrder remote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(remote);
        return NoteCoreAsync(channel, remote, cancellationToken);
    }

    private async Task<string> NoteCoreAsync(EcommerceChannel channel, RemoteOrder remote, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(
            "ecommerce.order.note",
            locale: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = remote.Number, ["channel"] = channel.Name },
            cancellationToken).ConfigureAwait(false) ?? $"E-commerce order {remote.Number} imported from {channel.Name}";

    private async Task<(IReadOnlyList<SalesOrderLineInput> Lines, int Unresolved)> LinesCoreAsync(Guid channelId, RemoteOrder remote, CancellationToken cancellationToken)
    {
        var unresolved = 0;
        var items = new List<SalesOrderLineInput>(remote.Lines.Count);
        foreach (var line in remote.Lines)
        {
            var product = await resolver.ResolveAsync(channelId, line, cancellationToken).ConfigureAwait(false);
            if (product is null && line.RemoteProductId is not null)
            {
                unresolved++;
            }

            items.Add(new SalesOrderLineInput(
                product,
                await DescriptionAsync(line, cancellationToken).ConfigureAwait(false),
                line.Quantity,
                line.UnitPrice,
                line.TaxRate,
                DiscountPercentage: 0m));
        }

        return (items, unresolved);
    }

    private async Task<string> DescriptionAsync(RemoteOrderLine line, CancellationToken cancellationToken)
    {
        if (line.ShippingMethod is { } method)
        {
            var fallback = await translator.TranslateAsync("ecommerce.order.shipping_fallback", locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? "Shipping";
            var shown = method.Length > 0 ? method : fallback;
            return await translator.TranslateAsync(
                "ecommerce.order.shipping",
                locale: null,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["method"] = shown },
                cancellationToken).ConfigureAwait(false) ?? $"Shipping: {shown}";
        }

        if (line.Name.Length > 0)
        {
            return line.Name;
        }

        var id = line.RemoteVariantId ?? line.RemoteProductId ?? line.Sku ?? "-";
        return await translator.TranslateAsync(
            "ecommerce.order.line_fallback",
            locale: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["id"] = id },
            cancellationToken).ConfigureAwait(false) ?? $"Item {id}";
    }
}
