// <copyright file="VerifyTimeIntegrityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>
/// Handles <see cref="VerifyTimeIntegrityQuery"/>: walks the hashed entries of the company in order and checks that each one
/// matches a fresh hash and points to the hash of its predecessor. Only the owners and administrators verify the chain.
/// </summary>
/// <param name="actors">The actors.</param>
/// <param name="history">The history.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class VerifyTimeIntegrityQueryHandler(TimeActors actors, IRepository<TimeAuditRecord> history, IQueryExecutor executor, ITenantProvider tenant)
    : IRequestHandler<VerifyTimeIntegrityQuery, TimeIntegrityDto>
{
    private const int BatchSize = 500;

    /// <inheritdoc/>
    public Task<TimeIntegrityDto> Handle(VerifyTimeIntegrityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<TimeIntegrityDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var company = tenant.TenantId ?? Guid.Empty;
        string? previous = null;
        var checkedEntries = 0;
        while (true)
        {
            var batch = await executor.ToListAsync(
                history.Query().Where(x => x.RecordHash != null).OrderBy(x => x.OccurredAt).ThenBy(x => x.Id).Skip(checkedEntries).Take(BatchSize),
                cancellationToken).ConfigureAwait(false);
            foreach (var row in batch)
            {
                var content = new TimeAuditContent(company, row.UserId, row.EntityType, row.EntityId, row.Action, TimeReportJson.ToValues(row.BeforeValues), TimeReportJson.ToValues(row.AfterValues), row.ActorId, row.OccurredAt);
                if (!string.Equals(TimeAuditChain.ComputeHash(content, previous), row.RecordHash, StringComparison.Ordinal) || !string.Equals(row.PrevHash, previous, StringComparison.Ordinal))
                {
                    return new TimeIntegrityDto(Verified: false, checkedEntries, row.Id);
                }

                previous = row.RecordHash;
                checkedEntries++;
            }

            if (batch.Count < BatchSize)
            {
                return new TimeIntegrityDto(Verified: true, checkedEntries, BrokenAtId: null);
            }
        }
    }
}
