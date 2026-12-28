// <copyright file="ListSharesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Lists the shares of a record (owner or administrator).</summary>
/// <param name="shares">The shares.</param>
/// <param name="resources">The shared records.</param>
/// <param name="access">Who reaches what.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSharesQueryHandler(IRepository<BiShare> shares, BiResources resources, BiAccess access, IMapper mapper)
    : IRequestHandler<ListSharesQuery, IReadOnlyList<ShareDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ShareDto>> Handle(ListSharesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ShareDto>> HandleCoreAsync(ListSharesQuery request, CancellationToken cancellationToken)
    {
        var type = request.ResourceType!;
        var resource = await resources.GetAsync(type, request.ResourceId!.Value, cancellationToken).ConfigureAwait(false);
        await access.RequireControlAsync(resource, cancellationToken).ConfigureAwait(false);
        var id = resource.Id;
        var rows = await shares.ListAsync(s => s.ResourceType == type && s.ResourceId == id, cancellationToken).ConfigureAwait(false);
        var names = await access.NamesAsync(rows.Select(s => s.UserId), cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(s => s.CreatedAt).ThenBy(s => s.Id).Select(s => mapper.Map<ShareDto>(s) with { UserName = names.GetValueOrDefault(s.UserId) })];
    }
}
