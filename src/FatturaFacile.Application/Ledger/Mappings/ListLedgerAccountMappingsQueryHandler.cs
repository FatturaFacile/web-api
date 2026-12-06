// <copyright file="ListLedgerAccountMappingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// Handles <see cref="ListLedgerAccountMappingsQuery"/> (Laravel "GetAccountMappingsHandler").
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListLedgerAccountMappingsQueryHandler(IRepository<LedgerAccountMapping> mappings, IRepository<LedgerAccount> accounts, IQueryExecutor executor)
    : IRequestHandler<ListLedgerAccountMappingsQuery, LedgerAccountMappingsDto>
{
    /// <inheritdoc/>
    public Task<LedgerAccountMappingsDto> Handle(ListLedgerAccountMappingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<LedgerMappingStandardGroupDto> BuildTree(IReadOnlyList<LedgerAccountMapping> list, IReadOnlyDictionary<Guid, LedgerAccount> byId)
    {
        var tree = new List<LedgerMappingStandardGroupDto>();
        foreach (var standard in list.GroupBy(m => m.SourceStandard, StringComparer.Ordinal))
        {
            var groups = standard
                .GroupBy(m => m.SourceAccountId)
                .Select(group =>
                {
                    var source = byId.GetValueOrDefault(group.Key);
                    return new LedgerMappingAccountGroupDto(
                        group.Key,
                        source?.AccountCode ?? string.Empty,
                        source?.Name ?? string.Empty,
                        [.. group.Select(m => new LedgerMappingTargetDto(m.Id, m.TargetAccountId, m.TargetStandard, m.TargetAccountCode, m.TargetAccountName, m.MappingType, m.IsBidirectional, m.AllocationPercentage, m.IsActive))]);
                })
                .ToList();
            tree.Add(new LedgerMappingStandardGroupDto(standard.Key, groups));
        }

        return tree;
    }

    private async Task<LedgerAccountMappingsDto> HandleCoreAsync(ListLedgerAccountMappingsQuery request, CancellationToken cancellationToken)
    {
        var query = mappings.Query();
        if (request.SourceAccountId is { } sourceId)
        {
            query = query.Where(m => m.SourceAccountId == sourceId);
        }

        if (!string.IsNullOrEmpty(request.SourceStandard))
        {
            var sourceStandard = request.SourceStandard;
            query = query.Where(m => m.SourceStandard == sourceStandard);
        }

        if (!string.IsNullOrEmpty(request.TargetStandard))
        {
            var targetStandard = request.TargetStandard;
            query = query.Where(m => m.TargetStandard == targetStandard);
        }

        if (request.IsActive is { } isActive)
        {
            query = query.Where(m => m.IsActive == isActive);
        }

        var list = await executor.ToListAsync(query.OrderBy(m => m.SourceStandard).ThenBy(m => m.TargetStandard).ThenBy(m => m.TargetAccountCode), cancellationToken).ConfigureAwait(false);
        IReadOnlyList<LedgerAccountMapping> incoming = [];
        if (request.SourceAccountId is { } targetId)
        {
            incoming = await executor
                .ToListAsync(mappings.Query().Where(m => m.TargetAccountId == targetId && m.IsBidirectional).OrderBy(m => m.SourceStandard), cancellationToken)
                .ConfigureAwait(false);
        }

        var every = await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var byId = every.GroupBy(a => a.Id).ToDictionary(g => g.Key, g => g.First());
        return new LedgerAccountMappingsDto(
            [.. list.Select(m => LedgerAccountPresenter.ToDto(m, byId.GetValueOrDefault(m.SourceAccountId)))],
            [.. incoming.Select(m => LedgerAccountPresenter.ToDto(m, byId.GetValueOrDefault(m.SourceAccountId)))],
            BuildTree(list, byId));
    }
}
