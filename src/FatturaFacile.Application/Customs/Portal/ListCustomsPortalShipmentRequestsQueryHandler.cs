// <copyright file="ListCustomsPortalShipmentRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Portal;

/// <summary>Handles <see cref="ListCustomsPortalShipmentRequestsQuery"/>.</summary>
/// <param name="access">The magic link.</param>
/// <param name="requests">The requests.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCustomsPortalShipmentRequestsQueryHandler(CustomsPortalAccess access, IRepository<CustomsShipmentRequest> requests, IMapper mapper)
    : IRequestHandler<ListCustomsPortalShipmentRequestsQuery, IReadOnlyList<CustomsShipmentRequestDto>>
{
    private const int Limit = 100;

    /// <inheritdoc/>
    public Task<IReadOnlyList<CustomsShipmentRequestDto>> Handle(ListCustomsPortalShipmentRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CustomsShipmentRequestDto>> HandleCoreAsync(ListCustomsPortalShipmentRequestsQuery request, CancellationToken cancellationToken)
    {
        var link = await access.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var contact = link.ContactId;
        var found = await requests.ListAsync(r => r.ContactId == contact, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).Take(Limit).Select(mapper.Map<CustomsShipmentRequestDto>)];
    }
}
