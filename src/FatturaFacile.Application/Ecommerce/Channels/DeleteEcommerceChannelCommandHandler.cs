// <copyright file="DeleteEcommerceChannelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Handles <see cref="DeleteEcommerceChannelCommand"/>: the channel and its mappings are deleted.
/// </summary>
/// <param name="catalogue">The channels.</param>
/// <param name="channels">The channel repository.</param>
/// <param name="mappings">The mappings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteEcommerceChannelCommandHandler(
    EcommerceChannelCatalogue catalogue,
    IRepository<EcommerceChannel> channels,
    IRepository<EcommerceMapping> mappings,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteEcommerceChannelCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteEcommerceChannelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var channel = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        foreach (var mapping in await mappings.ListAsync(m => m.ChannelId == id, cancellationToken).ConfigureAwait(false))
        {
            mappings.Remove(mapping);
        }

        channels.Remove(channel);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
