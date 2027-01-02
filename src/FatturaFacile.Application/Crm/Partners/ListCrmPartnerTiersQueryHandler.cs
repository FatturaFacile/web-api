// <copyright file="ListCrmPartnerTiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="ListCrmPartnerTiersQuery"/>.</summary>
/// <param name="tiers">The tiers.</param>
public sealed class ListCrmPartnerTiersQueryHandler(IRepository<CrmPartnerTier> tiers)
    : IRequestHandler<ListCrmPartnerTiersQuery, IReadOnlyList<CrmPartnerTierDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmPartnerTierDto>> Handle(ListCrmPartnerTiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmPartnerTierDto>> HandleCoreAsync(ListCrmPartnerTiersQuery request, CancellationToken cancellationToken)
    {
        var rows = await tiers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var wanted = rows.Where(t => request.Id is null || t.Id == request.Id).OrderBy(t => t.Rank).ThenBy(t => t.Code, StringComparer.Ordinal).ToList();
        return request.Id is { } id && wanted.Count == 0
            ? throw EntityNotFoundException.For(nameof(CrmPartnerTier), id)
            : [.. wanted.Select(CrmPartnerTierDto.From)];
    }
}
