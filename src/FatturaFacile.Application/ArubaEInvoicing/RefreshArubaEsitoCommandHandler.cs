// <copyright file="RefreshArubaEsitoCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="RefreshArubaEsitoCommand"/>: an answer that is settled is returned as it is.</summary>
/// <param name="esiti">The answers of the buyer.</param>
/// <param name="refresher">The refresher.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshArubaEsitoCommandHandler(IRepository<ArubaEsitoCommittente> esiti, ArubaEsitoRefresher refresher, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<RefreshArubaEsitoCommand, ArubaEsitoDto>
{
    /// <inheritdoc/>
    public Task<ArubaEsitoDto> Handle(RefreshArubaEsitoCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaEsitoDto> HandleCoreAsync(RefreshArubaEsitoCommand request, CancellationToken cancellationToken)
    {
        var esito = await esiti.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.EsitoNotFound();
        await refresher.RefreshAsync(esito, cancellationToken).ConfigureAwait(false);
        esiti.Update(esito);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ArubaEsitoDto>(esito);
    }
}
