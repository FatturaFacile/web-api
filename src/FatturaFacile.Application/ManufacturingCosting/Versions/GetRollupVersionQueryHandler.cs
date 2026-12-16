// <copyright file="GetRollupVersionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Handles <see cref="GetRollupVersionQuery"/>.</summary>
/// <param name="store">The versions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetRollupVersionQueryHandler(RollupVersionStore store, IMapper mapper)
    : IRequestHandler<GetRollupVersionQuery, RollupVersionDto>
{
    /// <inheritdoc/>
    public Task<RollupVersionDto> Handle(GetRollupVersionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RollupVersionDto> HandleCoreAsync(GetRollupVersionQuery request, CancellationToken cancellationToken)
    {
        var version = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<RollupVersionDto>(version);
    }
}
