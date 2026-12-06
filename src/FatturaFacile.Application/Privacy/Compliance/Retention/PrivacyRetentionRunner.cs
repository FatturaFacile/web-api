// <copyright file="PrivacyRetentionRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Runs a retention policy (Laravel "PrivacyRetentionService::runPolicy"): the rows older than the configured days are
/// anonymised, never deleted. A dry run counts the rows without touching them.
/// </summary>
/// <param name="runs">The run repository.</param>
/// <param name="policies">The policy repository.</param>
/// <param name="tables">The personal data tables.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
public sealed class PrivacyRetentionRunner(
    IRepository<PrivacyRetentionRun> runs,
    IRepository<PrivacyRetentionPolicy> policies,
    PersonalDataTables tables,
    IDateTimeProvider clock,
    ICurrentUserService currentUser)
{
    /// <summary>
    /// The number of identifiers a dry run reports.
    /// </summary>
    public const int SampleSize = 20;

    /// <summary>
    /// Runs a policy; the caller saves the changes.
    /// </summary>
    /// <param name="policy">The policy.</param>
    /// <param name="dryRun">Whether the rows are only counted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run, added to the repository.</returns>
    public Task<PrivacyRetentionRun> RunAsync(PrivacyRetentionPolicy policy, bool dryRun, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return RunCoreAsync(policy, dryRun, cancellationToken);
    }

    private async Task<PrivacyRetentionRun> RunCoreAsync(PrivacyRetentionPolicy policy, bool dryRun, CancellationToken cancellationToken)
    {
        var started = clock.UtcNow;
        var run = new PrivacyRetentionRun(policy.EntryKey, dryRun, started);
        var entry = PersonalDataRegistry.Find(policy.EntryKey);
        if (entry is not { SupportsRetentionPolicy: true })
        {
            Finish(run, policy, 0, 0, PrivacyRetentionRunStatuses.Skipped, new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = "The table is no longer eligible for a retention policy." });
            await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
            return run;
        }

        var cutoff = started.AddDays(-policy.RetentionDays);
        var pending = await tables.PendingContactPersonsAsync(cutoff, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["cutoff"] = cutoff.ToString("O", System.Globalization.CultureInfo.InvariantCulture),
            ["retention_days"] = policy.RetentionDays,
        };
        var processed = 0;
        if (dryRun)
        {
            details["sample_ids"] = pending.Take(SampleSize).Select(p => p.Id).ToList();
        }
        else
        {
            foreach (var person in pending)
            {
                tables.Anonymise(person);
                processed++;
            }

            details["columns"] = entry.PersonalColumns;
            details["skipped_columns"] = Array.Empty<string>();
            policy.MarkRun(clock.UtcNow);
            policies.Update(policy);
        }

        Finish(run, policy, pending.Count, processed, PrivacyRetentionRunStatuses.Completed, details);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        return run;
    }

    private void Finish(PrivacyRetentionRun run, PrivacyRetentionPolicy policy, int matched, int processed, string status, Dictionary<string, object?> details) =>
        run.Finish(policy.Id, matched, processed, status, clock.UtcNow, PrivacyJson.ToElement(details), currentUser.UserId);
}
