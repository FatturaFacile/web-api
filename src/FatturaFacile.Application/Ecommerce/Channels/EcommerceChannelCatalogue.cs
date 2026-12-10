// <copyright file="EcommerceChannelCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Reads the channels of the company and keeps their name unique.
/// </summary>
/// <param name="channels">The channels.</param>
public sealed class EcommerceChannelCatalogue(IRepository<EcommerceChannel> channels)
{
    /// <summary>Gets a channel of the active company.</summary>
    /// <param name="id">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked channel.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such channel.</exception>
    public async Task<EcommerceChannel> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await channels.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EcommerceErrors.Channel();

    /// <summary>Requires a name that no other channel uses.</summary>
    /// <param name="name">The name.</param>
    /// <param name="except">The channel that is being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check passes.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The name is used.</exception>
    public async Task RequireFreeNameAsync(string name, Guid? except, CancellationToken cancellationToken)
    {
        if (await channels.AnyAsync(c => c.Name == name && c.Id != except, cancellationToken).ConfigureAwait(false))
        {
            throw EcommerceErrors.ChannelName();
        }
    }
}
