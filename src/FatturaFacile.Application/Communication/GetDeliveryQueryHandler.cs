// <copyright file="GetDeliveryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="GetDeliveryQuery"/>.</summary>
/// <param name="logs">The delivery log.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetDeliveryQueryHandler(IRepository<DeliveryLog> logs, IMapper mapper) : IRequestHandler<GetDeliveryQuery, DeliveryLogDto>
{
    /// <inheritdoc/>
    public Task<DeliveryLogDto> Handle(GetDeliveryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DeliveryLogDto> HandleCoreAsync(GetDeliveryQuery request, CancellationToken cancellationToken)
    {
        var log = await logs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return log is { IsDeleted: false } ? mapper.Map<DeliveryLogDto>(log) : throw CommunicationErrors.DeliveryNotFound();
    }
}
