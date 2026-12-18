// <copyright file="GetDeliveryProofQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Deliveries;

/// <summary>Handles <see cref="GetDeliveryProofQuery"/>.</summary>
/// <param name="access">The delivery access.</param>
/// <param name="logs">The access log.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetDeliveryProofQueryHandler(DeliveryAccess access, IRepository<DocumentAccessLog> logs, IMapper mapper) : IRequestHandler<GetDeliveryProofQuery, DeliveryProofDto>
{
    /// <inheritdoc/>
    public Task<DeliveryProofDto> Handle(GetDeliveryProofQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DeliveryProofDto> HandleCoreAsync(GetDeliveryProofQuery request, CancellationToken cancellationToken)
    {
        var (delivery, _) = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = delivery.Id;
        var entries = await logs.ListAsync(x => x.DeliveryId == id, cancellationToken).ConfigureAwait(false);
        return new DeliveryProofDto(mapper.Map<DocumentDeliveryDto>(delivery), [.. entries.OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.Id).Select(mapper.Map<DocumentAccessLogDto>)]);
    }
}
