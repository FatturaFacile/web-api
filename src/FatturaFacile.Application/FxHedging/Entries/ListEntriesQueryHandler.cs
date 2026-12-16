// <copyright file="ListEntriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Entries;

/// <summary>Handles <see cref="ListEntriesQuery"/>.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="entries">The accounting entries.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListEntriesQueryHandler(
    IRepository<FxDerivativeContract> contracts,
    IRepository<FxAccountingEntry> entries,
    IQueryExecutor executor,
    IMapper mapper) : IRequestHandler<ListEntriesQuery, IReadOnlyList<EntryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EntryDto>> Handle(ListEntriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<EntryDto>> HandleCoreAsync(ListEntriesQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.ContractId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        var query = entries.Query().Where(e => e.ContractId == contract.Id).OrderBy(e => e.EntryDate).ThenBy(e => e.CreatedAt);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<EntryDto>)];
    }
}
