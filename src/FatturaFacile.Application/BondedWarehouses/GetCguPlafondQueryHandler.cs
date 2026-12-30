// <copyright file="GetCguPlafondQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="GetCguPlafondQuery"/>.
/// </summary>
/// <param name="authorizations">The authorizations.</param>
public sealed class GetCguPlafondQueryHandler(IRepository<CustomsWarehouseAuthorization> authorizations)
    : IRequestHandler<GetCguPlafondQuery, IReadOnlyList<PlafondDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PlafondDto>> Handle(GetCguPlafondQuery request, CancellationToken cancellationToken)
    {
        var customs = await authorizations.ListAsync(a => a.RegimeType != BondedWarehouseVocabulary.VatDepot, cancellationToken).ConfigureAwait(false);
        return customs.OrderBy(a => a.AuthorizationCode, StringComparer.Ordinal).Select(PlafondDtoFactory.From).ToList();
    }
}
