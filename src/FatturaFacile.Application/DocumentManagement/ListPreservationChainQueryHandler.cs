// <copyright file="ListPreservationChainQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListPreservationChainQuery"/>.</summary>
/// <param name="chain">The chain.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPreservationChainQueryHandler(DmsPreservationChain chain, IMapper mapper)
    : IRequestHandler<ListPreservationChainQuery, IReadOnlyList<DmsPreservationLinkDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsPreservationLinkDto>> Handle(ListPreservationChainQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DmsPreservationLinkDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await chain.ListAsync(cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<DmsPreservationLinkDto>)];
    }
}
