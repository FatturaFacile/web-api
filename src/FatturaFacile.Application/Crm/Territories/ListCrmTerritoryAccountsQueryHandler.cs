// <copyright file="ListCrmTerritoryAccountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Handles <see cref="ListCrmTerritoryAccountsQuery"/>.</summary>
/// <param name="territories">The territories.</param>
/// <param name="accounts">The accounts.</param>
public sealed class ListCrmTerritoryAccountsQueryHandler(IRepository<CrmSalesTerritory> territories, IRepository<CrmAccount> accounts)
    : IRequestHandler<ListCrmTerritoryAccountsQuery, IReadOnlyList<CrmTerritoryAccountDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmTerritoryAccountDto>> Handle(ListCrmTerritoryAccountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmTerritoryAccountDto>> HandleCoreAsync(ListCrmTerritoryAccountsQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        if (!await territories.AnyAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(CrmSalesTerritory), id);
        }

        var found = await accounts.ListAsync(a => a.TerritoryId == id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase).Select(CrmTerritoryAccountDto.From)];
    }
}
