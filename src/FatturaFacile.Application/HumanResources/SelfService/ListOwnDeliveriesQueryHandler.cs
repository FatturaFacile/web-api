// <copyright file="ListOwnDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="ListOwnDeliveriesQuery"/>.</summary>
/// <param name="own">The own record.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOwnDeliveriesQueryHandler(OwnEmployee own, IRepository<DocumentDelivery> deliveries, IMapper mapper) : IRequestHandler<ListOwnDeliveriesQuery, IReadOnlyList<DocumentDeliveryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DocumentDeliveryDto>> Handle(ListOwnDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DocumentDeliveryDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = (await own.GetAsync(cancellationToken).ConfigureAwait(false)).Id;
        var found = await deliveries.ListAsync(x => x.EmployeeId == id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(x => x.PublishedAt).Select(mapper.Map<DocumentDeliveryDto>)];
    }
}
