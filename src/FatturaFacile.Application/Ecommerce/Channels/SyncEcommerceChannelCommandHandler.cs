// <copyright file="SyncEcommerceChannelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Ecommerce.Sync;
using MediatR;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Handles <see cref="SyncEcommerceChannelCommand"/>. A failing shop answers 502.
/// </summary>
/// <param name="catalogue">The channels.</param>
/// <param name="products">The publication of the catalogue.</param>
/// <param name="orders">The order pull.</param>
/// <param name="stock">The stock alignment.</param>
public sealed class SyncEcommerceChannelCommandHandler(
    EcommerceChannelCatalogue catalogue,
    EcommerceProductPusher products,
    EcommerceOrdersPuller orders,
    EcommerceStockPusher stock) : IRequestHandler<SyncEcommerceChannelCommand, IReadOnlyDictionary<string, object?>>
{
    private const string Disabled = "disabled";
    private const string Queued = "queued";

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(SyncEcommerceChannelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(SyncEcommerceChannelCommand command, CancellationToken cancellationToken)
    {
        var channel = await catalogue.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!channel.IsActive)
        {
            throw EcommerceErrors.Inactive();
        }

        var filters = command.Effective();
        var result = new Dictionary<string, object?>(StringComparer.Ordinal);
        try
        {
            if (filters.Contains(SyncEcommerceChannelCommand.Products, StringComparer.Ordinal))
            {
                result[SyncEcommerceChannelCommand.Products] = await products.PushAsync(channel, cancellationToken).ConfigureAwait(false);
            }

            if (filters.Contains(SyncEcommerceChannelCommand.Orders, StringComparer.Ordinal))
            {
                result[SyncEcommerceChannelCommand.Orders] = channel.SyncOrdersEnabled
                    ? await orders.PullAsync(channel, since: null, cancellationToken).ConfigureAwait(false)
                    : Disabled;
            }

            if (filters.Contains(SyncEcommerceChannelCommand.Stock, StringComparer.Ordinal))
            {
                if (channel.SyncStockEnabled)
                {
                    _ = await stock.PushAsync(channel, cancellationToken).ConfigureAwait(false);
                }

                result[SyncEcommerceChannelCommand.Stock] = channel.SyncStockEnabled ? Queued : Disabled;
            }
        }
        catch (EcommerceException exception)
        {
            throw exception.ToUpstreamFailure();
        }

        return result;
    }
}
