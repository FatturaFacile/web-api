// <copyright file="GetOmniMediaQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="GetOmniMediaQuery"/>; null when the token is not good or there is no document.</summary>
/// <param name="messages">The messages of every company.</param>
/// <param name="store">The file store.</param>
/// <param name="tokens">The download tokens.</param>
public sealed class GetOmniMediaQueryHandler(ICrossTenantReader<OmniMessage> messages, IPortalAttachmentStore store, OmniMediaToken tokens)
    : IRequestHandler<GetOmniMediaQuery, OmniMediaFile?>
{
    /// <inheritdoc/>
    public Task<OmniMediaFile?> Handle(GetOmniMediaQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniMediaFile?> HandleCoreAsync(GetOmniMediaQuery request, CancellationToken cancellationToken)
    {
        if (!tokens.Grants(request.Token, request.MessageId))
        {
            return null;
        }

        var id = request.MessageId;
        var message = (await messages.ListAsync(m => m.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (message is not { IsDeleted: false, AttachmentStoragePath: { } path })
        {
            return null;
        }

        var content = await store.ReadAsync(path, cancellationToken).ConfigureAwait(false);
        return content is null ? null : new OmniMediaFile(content, Path.GetFileName(path));
    }
}
