// <copyright file="ListChannelsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ListChannelsQuery"/>.</summary>
/// <param name="channels">The configurations.</param>
/// <param name="settings">The configuration rules.</param>
public sealed class ListChannelsQueryHandler(IRepository<CommunicationChannelSetting> channels, CommunicationChannelSettings settings)
    : IRequestHandler<ListChannelsQuery, IReadOnlyList<CommunicationChannelDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CommunicationChannelDto>> Handle(ListChannelsQuery request, CancellationToken cancellationToken) => HandleCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<CommunicationChannelDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await channels.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(r => r.Channel, StringComparer.Ordinal).Select(settings.Present)];
    }
}
