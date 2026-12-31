// <copyright file="DeleteShareCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Withdraws a share; a shared record without shares becomes private again.</summary>
/// <param name="shares">The shares.</param>
/// <param name="resources">The shared records.</param>
/// <param name="access">Who reaches what.</param>
public sealed class DeleteShareCommandHandler(IRepository<BiShare> shares, BiResources resources, BiAccess access)
    : IRequestHandler<DeleteShareCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteShareCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteShareCommand request, CancellationToken cancellationToken)
    {
        var share = await shares.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.ShareNotFound();
        var resource = await resources.GetAsync(share.ResourceType, share.ResourceId, cancellationToken).ConfigureAwait(false);
        await access.RequireControlAsync(resource, cancellationToken).ConfigureAwait(false);
        shares.Remove(share);
        var (type, resourceId, shareId) = (share.ResourceType, share.ResourceId, share.Id);
        if (string.Equals(resource.Visibility, BiVocabulary.Shared, StringComparison.Ordinal)
            && !await shares.AnyAsync(s => s.ResourceType == type && s.ResourceId == resourceId && s.Id != shareId, cancellationToken).ConfigureAwait(false))
        {
            resources.SetVisibility(resource, BiVocabulary.Private);
        }

        return Unit.Value;
    }
}
