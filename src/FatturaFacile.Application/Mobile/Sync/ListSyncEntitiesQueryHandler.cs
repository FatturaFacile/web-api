// <copyright file="ListSyncEntitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Common;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// Handles <see cref="ListSyncEntitiesQuery"/>.
/// </summary>
/// <param name="access">The access rules of the sync.</param>
/// <param name="options">The mobile settings.</param>
public sealed class ListSyncEntitiesQueryHandler(MobileSyncAccess access, IOptions<MobileOptions> options)
    : IRequestHandler<ListSyncEntitiesQuery, MobileSyncListing>
{
    /// <inheritdoc/>
    public Task<MobileSyncListing> Handle(ListSyncEntitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<MobileSyncListing> HandleCoreAsync(CancellationToken cancellationToken)
    {
        List<string> allowed = [];
        foreach (var entry in MobileSyncCatalog.All)
        {
            if (await access.AllowsAsync(entry, cancellationToken).ConfigureAwait(false))
            {
                allowed.Add(entry.Name);
            }
        }

        return new MobileSyncListing(allowed, options.Value.SyncPageSize);
    }
}
