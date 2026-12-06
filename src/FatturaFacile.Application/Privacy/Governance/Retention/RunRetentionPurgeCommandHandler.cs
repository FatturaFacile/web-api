// <copyright file="RunRetentionPurgeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// Handles <see cref="RunRetentionPurgeCommand"/> (Laravel "RetentionPurgeService::runForTenant"): a statutory locked or
/// archive-lock rule only counts the rows it keeps; any other enabled rule purges the expired rows of its module.
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="runs">The run log repository.</param>
/// <param name="targets">The rows of the other modules.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RunRetentionPurgeCommandHandler(
    IRepository<DataRetentionRule> rules,
    IRepository<RetentionRunLog> runs,
    IRetentionTargets targets,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<RunRetentionPurgeCommand, RetentionRunLogDto>
{
    /// <inheritdoc/>
    public Task<RetentionRunLogDto> Handle(RunRetentionPurgeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetentionRunLogDto> HandleCoreAsync(RunRetentionPurgeCommand command, CancellationToken cancellationToken)
    {
        var startedAt = clock.UtcNow;
        var enabled = await rules.ListAsync(r => r.IsEnabled, cancellationToken).ConfigureAwait(false);
        var details = new List<RetentionRunDetail>();
        var purged = 0;
        var anonymized = 0;
        foreach (var rule in enabled.OrderBy(r => r.ModuleCode, StringComparer.Ordinal))
        {
            if (rule.IsStatutoryLocked || string.Equals(rule.ActionOnExpiry, RetentionExpiryActions.ArchiveLock, StringComparison.Ordinal))
            {
                var rows = await targets.CountRowsAsync(rule.EntityClass, cancellationToken).ConfigureAwait(false);
                details.Add(new RetentionRunDetail(rule.ModuleCode, rows, 0, rows));
                continue;
            }

            var outcome = await targets.PurgeExpiredAsync(rule, startedAt.AddDays(-rule.RetentionDays), command.DryRun, cancellationToken).ConfigureAwait(false);
            details.Add(new RetentionRunDetail(rule.ModuleCode, outcome.Evaluated, outcome.Anonymized, 0));
            if (string.Equals(rule.ActionOnExpiry, RetentionExpiryActions.HardDelete, StringComparison.Ordinal))
            {
                purged += outcome.Anonymized;
            }
            else
            {
                anonymized += outcome.Anonymized;
            }
        }

        var log = new RetentionRunLog(startedAt, command.DryRun);
        log.Complete(clock.UtcNow, purged, anonymized, details);
        await runs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RetentionRunLogDto>(log);
    }
}
