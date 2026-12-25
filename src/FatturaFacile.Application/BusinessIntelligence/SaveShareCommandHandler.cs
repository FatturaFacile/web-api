// <copyright file="SaveShareCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Shares a record with a member; a private record becomes shared.</summary>
/// <param name="shares">The shares.</param>
/// <param name="resources">The shared records.</param>
/// <param name="access">Who reaches what.</param>
/// <param name="tenants">The company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveShareCommandHandler(
    IRepository<BiShare> shares,
    BiResources resources,
    BiAccess access,
    ITenantProvider tenants,
    IMapper mapper)
    : IRequestHandler<SaveShareCommand, ShareDto>
{
    /// <inheritdoc/>
    public Task<ShareDto> Handle(SaveShareCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShareDto> HandleCoreAsync(SaveShareCommand request, CancellationToken cancellationToken)
    {
        var type = request.ResourceType!;
        var userId = request.UserId!.Value;
        var resource = await resources.GetAsync(type, request.ResourceId!.Value, cancellationToken).ConfigureAwait(false);
        await access.RequireControlAsync(resource, cancellationToken).ConfigureAwait(false);
        if (!await access.IsMemberAsync(userId, cancellationToken).ConfigureAwait(false))
        {
            throw BiErrors.ShareNotMember();
        }

        if (resource.OwnerId == userId)
        {
            throw BiErrors.ShareWithOwner();
        }

        var id = resource.Id;
        var existing = await shares.ListAsync(s => s.ResourceType == type && s.ResourceId == id && s.UserId == userId, cancellationToken).ConfigureAwait(false);
        var share = existing.Count > 0 ? existing[0] : new BiShare { ResourceType = type, ResourceId = id, UserId = userId };
        share.Permission = request.Permission!;
        if (existing.Count > 0)
        {
            shares.Update(share);
        }
        else
        {
            share.AssignTenant(tenants.TenantId);
            await shares.AddAsync(share, cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(resource.Visibility, BiVocabulary.Private, StringComparison.Ordinal))
        {
            resources.SetVisibility(resource, BiVocabulary.Shared);
        }

        var names = await access.NamesAsync([userId], cancellationToken).ConfigureAwait(false);
        return mapper.Map<ShareDto>(share) with { UserName = names.GetValueOrDefault(userId) };
    }
}
