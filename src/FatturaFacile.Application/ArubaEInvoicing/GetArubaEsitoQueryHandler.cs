// <copyright file="GetArubaEsitoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaEsitoQuery"/>.</summary>
/// <param name="esiti">The answers of the buyer.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetArubaEsitoQueryHandler(IRepository<ArubaEsitoCommittente> esiti, IMapper mapper) : IRequestHandler<GetArubaEsitoQuery, ArubaEsitoDto>
{
    /// <inheritdoc/>
    public Task<ArubaEsitoDto> Handle(GetArubaEsitoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaEsitoDto> HandleCoreAsync(GetArubaEsitoQuery request, CancellationToken cancellationToken)
    {
        var esito = await esiti.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.EsitoNotFound();
        return mapper.Map<ArubaEsitoDto>(esito);
    }
}
