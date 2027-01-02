// <copyright file="ListCrmPartnersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="ListCrmPartnersQuery"/>.</summary>
/// <param name="partners">The partners.</param>
/// <param name="tiers">The tiers.</param>
public sealed class ListCrmPartnersQueryHandler(IRepository<CrmPartner> partners, IRepository<CrmPartnerTier> tiers)
    : IRequestHandler<ListCrmPartnersQuery, IReadOnlyList<CrmPartnerDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmPartnerDto>> Handle(ListCrmPartnersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmPartnerDto>> HandleCoreAsync(ListCrmPartnersQuery request, CancellationToken cancellationToken)
    {
        var rows = await partners.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var wanted = rows
            .Where(p => (request.Id is null || p.Id == request.Id) && (string.IsNullOrEmpty(request.Status) || string.Equals(p.Status, request.Status, StringComparison.Ordinal)))
            .OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (request.Id is { } id && wanted.Count == 0)
        {
            throw EntityNotFoundException.For(nameof(CrmPartner), id);
        }

        var byId = (await tiers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        return [.. wanted.Select(p => CrmPartnerDto.From(p, p.TierId is { } tier ? byId.GetValueOrDefault(tier) : null))];
    }
}
