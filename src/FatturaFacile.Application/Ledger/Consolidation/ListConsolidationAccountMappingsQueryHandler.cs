// <copyright file="ListConsolidationAccountMappingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="ListConsolidationAccountMappingsQuery"/>: the mappings by group account code.
/// </summary>
/// <param name="store">The group store.</param>
/// <param name="mappings">The group account mapping repository.</param>
public sealed class ListConsolidationAccountMappingsQueryHandler(ConsolidationGroupStore store, IRepository<ConsolidationAccountMapping> mappings)
    : IRequestHandler<ListConsolidationAccountMappingsQuery, IReadOnlyList<ConsolidationAccountMappingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ConsolidationAccountMappingDto>> Handle(ListConsolidationAccountMappingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ConsolidationAccountMappingDto>> HandleCoreAsync(ListConsolidationAccountMappingsQuery request, CancellationToken cancellationToken)
    {
        var group = await store.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var rows = await mappings.ListAsync(m => m.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(m => m.GroupAccountCode, StringComparer.Ordinal).ThenBy(m => m.MemberTenantId).Select(ConsolidationAccountMappingDto.From)];
    }
}
