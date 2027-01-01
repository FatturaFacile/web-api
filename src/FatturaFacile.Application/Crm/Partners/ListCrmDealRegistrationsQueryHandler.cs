// <copyright file="ListCrmDealRegistrationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="ListCrmDealRegistrationsQuery"/>.</summary>
/// <param name="deals">The registrations.</param>
/// <param name="partners">The partners.</param>
public sealed class ListCrmDealRegistrationsQueryHandler(IRepository<CrmDealRegistration> deals, IRepository<CrmPartner> partners)
    : IRequestHandler<ListCrmDealRegistrationsQuery, IReadOnlyList<CrmDealRegistrationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmDealRegistrationDto>> Handle(ListCrmDealRegistrationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(CrmDealRegistration deal, ListCrmDealRegistrationsQuery request)
    {
        var identified = (request.Id is null || deal.Id == request.Id) && (request.PartnerId is null || deal.PartnerId == request.PartnerId);
        return identified && (string.IsNullOrEmpty(request.Status) || string.Equals(deal.Status, request.Status, StringComparison.Ordinal));
    }

    private async Task<IReadOnlyList<CrmDealRegistrationDto>> HandleCoreAsync(ListCrmDealRegistrationsQuery request, CancellationToken cancellationToken)
    {
        var rows = await deals.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var wanted = rows
            .Where(d => Matches(d, request))
            .OrderByDescending(d => d.RegisteredOn)
            .ThenByDescending(d => d.Id)
            .ToList();
        if (request.Id is { } id && wanted.Count == 0)
        {
            throw EntityNotFoundException.For(nameof(CrmDealRegistration), id);
        }

        var byId = (await partners.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return [.. wanted.Select(d => CrmDealRegistrationDto.From(d, byId.GetValueOrDefault(d.PartnerId)))];
    }
}
