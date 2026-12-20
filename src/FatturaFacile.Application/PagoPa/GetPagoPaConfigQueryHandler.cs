// <copyright file="GetPagoPaConfigQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="GetPagoPaConfigQuery"/>.</summary>
/// <param name="store">The configurations.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPagoPaConfigQueryHandler(PagoPaConfigStore store, IMapper mapper)
    : IRequestHandler<GetPagoPaConfigQuery, PagoPaConfigDto>
{
    /// <inheritdoc/>
    public Task<PagoPaConfigDto> Handle(GetPagoPaConfigQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaConfigDto> HandleCoreAsync(GetPagoPaConfigQuery request, CancellationToken cancellationToken)
    {
        var config = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PagoPaConfigDto>(config);
    }
}
