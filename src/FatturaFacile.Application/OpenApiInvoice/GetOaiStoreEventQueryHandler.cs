// <copyright file="GetOaiStoreEventQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiStoreEventQuery"/>.</summary>
/// <param name="rows">The journal.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOaiStoreEventQueryHandler(OaiStoreEvents rows, IMapper mapper)
    : IRequestHandler<GetOaiStoreEventQuery, OaiStoreEventDto>
{
    /// <inheritdoc/>
    public Task<OaiStoreEventDto> Handle(GetOaiStoreEventQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiStoreEventDto> HandleCoreAsync(GetOaiStoreEventQuery request, CancellationToken cancellationToken)
        => mapper.Map<OaiStoreEventDto>(await rows.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
