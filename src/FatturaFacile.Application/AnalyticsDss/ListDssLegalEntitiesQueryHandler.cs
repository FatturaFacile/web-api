// <copyright file="ListDssLegalEntitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Handles <see cref="ListDssLegalEntitiesQuery"/>.</summary>
/// <param name="companies">The companies.</param>
/// <param name="ledger">The ledger reader.</param>
/// <param name="scope">The company scope of the user.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="master">The master data.</param>
public sealed class ListDssLegalEntitiesQueryHandler(IRepository<Company> companies, DssLedgerReader ledger, ICompanyBranchProvider scope, IMapper mapper, DssMasterData master)
    : IRequestHandler<ListDssLegalEntitiesQuery, IReadOnlyList<DssLegalEntityDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DssLegalEntityDto>> Handle(ListDssLegalEntitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DssLegalEntityDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = (await companies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Where(c => scope.AllowedCompanyIds is not { } allowed || allowed.Contains(c.Id))
            .OrderBy(c => c.LegalName, StringComparer.OrdinalIgnoreCase)
            .ToList();
        List<DssLegalEntityDto> entities = [.. mapper.Map<List<DssLegalEntityDto>>(rows)];
        var directory = await master.DirectoryAsync(cancellationToken).ConfigureAwait(false);

        // What has no company belongs to the tenant itself; it is offered when such entries exist or there are no companies.
        if (entities.Count == 0 || await ledger.HasUnassignedEntriesAsync(cancellationToken).ConfigureAwait(false))
        {
            entities.Add(new DssLegalEntityDto(directory.TenantId, directory.TenantName, directory.TenantCurrency));
        }

        return entities;
    }
}
