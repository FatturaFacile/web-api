// <copyright file="CalendarSyncEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Publishes the ERP records of a member to a bound calendar and follows what happens there.</summary>
/// <param name="events">The published events.</param>
/// <param name="bindings">The bindings.</param>
/// <param name="items">The ERP records.</param>
/// <param name="tokens">The calendar access.</param>
/// <param name="vault">The token vault.</param>
/// <param name="gateway">The calendars.</param>
/// <param name="users">The people.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one run.")]
public sealed class CalendarSyncEngine(
    IRepository<CalendarSyncedEvent> events,
    IRepository<CalendarSyncBinding> bindings,
    ErpCalendarItems items,
    CalendarTokens tokens,
    WorkspaceTokenVault vault,
    ICalendarGateway gateway,
    IUserDirectory users,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    private const string Tombstone = "deleted:";

    private const string Dirty = "dirty";

    private const string DeltaKey = "delta";

    private const int DaysBack = 7;

    private const int DaysForward = 120;

    private const int ErrorMaxLength = 500;

    /// <summary>Runs the synchronisation of a binding and saves the outcome. Provider failures are reported, not raised.</summary>
    /// <param name="binding">The binding.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<CalendarSyncReportDto> SyncAsync(CalendarSyncBinding binding, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(binding);
        return SyncCoreAsync(binding, cancellationToken);
    }

    private static async Task GuardAsync(Func<Task> step, CalendarSyncReportDto report)
    {
        try
        {
            await step().ConfigureAwait(false);
        }
        catch (UpstreamFailureException exception)
        {
            report.Failed++;
            report.Error ??= exception.Message;
        }
    }

    private async Task<CalendarSyncReportDto> SyncCoreAsync(CalendarSyncBinding binding, CancellationToken cancellationToken)
    {
        var report = new CalendarSyncReportDto();
        try
        {
            var token = await tokens.AccessAsync(binding.UserId, binding.Provider, cancellationToken).ConfigureAwait(false);
            var access = new CalendarAccess(binding.Provider, token, binding.ExternalCalendarId);
            var now = clock.GetUtcNow().UtcDateTime;
            var window = new CalendarWindow(now.Date.AddDays(-DaysBack), now.Date.AddDays(DaysForward + 1).AddTicks(-1));
            var mapped = await events.ListAsync(e => e.BindingId == binding.Id, cancellationToken).ConfigureAwait(false);
            var reads = string.Equals(binding.SyncDirection, CalendarSyncDirections.BiDirectional, StringComparison.Ordinal);
            var next = reads ? await PullAsync(access, binding, window, mapped, report, cancellationToken).ConfigureAwait(false) : null;
            await PushAsync(access, binding, window, mapped, report, cancellationToken).ConfigureAwait(false);
            binding.ProtectedDeltaToken = next is null ? null : vault.Seal(new Dictionary<string, string>(StringComparer.Ordinal) { [DeltaKey] = next });
            binding.LastSyncedAt = now;
        }
        catch (Exception exception) when (exception is UpstreamFailureException or ConflictException)
        {
            report.Error = exception.Message;
        }

        binding.LastSyncError = report.Error is { Length: > ErrorMaxLength } ? report.Error[..ErrorMaxLength] : report.Error;
        bindings.Update(binding);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return report;
    }

    private async Task<string?> PullAsync(
        CalendarAccess access,
        CalendarSyncBinding binding,
        CalendarWindow window,
        IReadOnlyList<CalendarSyncedEvent> mapped,
        CalendarSyncReportDto report,
        CancellationToken cancellationToken)
    {
        var current = vault.Open(binding.ProtectedDeltaToken).GetValueOrDefault(DeltaKey);
        var delta = await gateway.DeltaAsync(access, current, window, cancellationToken).ConfigureAwait(false);
        if (delta.ResetRequired)
        {
            delta = await gateway.DeltaAsync(access, syncToken: null, window, cancellationToken).ConfigureAwait(false);
        }

        foreach (var changed in delta.Changed)
        {
            if (mapped.FirstOrDefault(m => string.Equals(m.ExternalEventId, changed.Id, StringComparison.Ordinal)) is not { } mapping)
            {
                continue;
            }

            if (string.Equals(changed.Content.Hash(), mapping.LastSyncedHash, StringComparison.Ordinal))
            {
                report.Echoes++;
            }
            else
            {
                // The ERP owns these records: the next push writes them again.
                mapping.LastSyncedHash = Dirty;
            }

            mapping.ExternalEtag = changed.Etag ?? mapping.ExternalEtag;
            events.Update(mapping);
        }

        foreach (var id in delta.DeletedIds)
        {
            var mapping = mapped.FirstOrDefault(m => string.Equals(m.ExternalEventId, id, StringComparison.Ordinal));
            if (mapping?.LastSyncedHash.StartsWith(Tombstone, StringComparison.Ordinal) == false)
            {
                mapping.LastSyncedHash = Tombstone + (string.Equals(mapping.LastSyncedHash, Dirty, StringComparison.Ordinal) ? string.Empty : mapping.LastSyncedHash);
                events.Update(mapping);
            }
        }

        return delta.NextToken ?? current;
    }

    private async Task PushAsync(
        CalendarAccess access,
        CalendarSyncBinding binding,
        CalendarWindow window,
        IReadOnlyList<CalendarSyncedEvent> mapped,
        CalendarSyncReportDto report,
        CancellationToken cancellationToken)
    {
        var person = await users.FindAsync(binding.UserId, cancellationToken).ConfigureAwait(false);
        var locale = LocaleCode.ResolveBestMatch(person?.Locale) ?? LocaleCode.Default;
        List<(string Type, bool Enabled)> kinds = [(CalendarEntityTypes.Leave, binding.SyncApprovedLeaves), (CalendarEntityTypes.TaxDeadline, binding.SyncTaxDeadlines)];
        foreach (var (type, enabled) in kinds)
        {
            var records = enabled
                ? await items.ListAsync(type, binding.UserId, binding.TenantId!.Value, window, locale, cancellationToken).ConfigureAwait(false)
                : [];
            var published = mapped.Where(m => string.Equals(m.EntityType, type, StringComparison.Ordinal)).ToList();
            foreach (var record in records)
            {
                var mapping = published.FirstOrDefault(m => m.EntityId == record.EntityId);
                await GuardAsync(() => PushOneAsync(access, binding, type, record, mapping, report, cancellationToken), report).ConfigureAwait(false);
            }

            // Records that vanished while their event is still inside the window, and kinds the member switched off.
            var seen = records.Select(r => r.EntityId).ToHashSet();
            foreach (var gone in published.Where(m => !seen.Contains(m.EntityId) && (!enabled || m.EventEndsAt is null || m.EventEndsAt >= window.From)))
            {
                await GuardAsync(() => RemoveAsync(access, gone, report, cancellationToken), report).ConfigureAwait(false);
            }
        }
    }

    private async Task PushOneAsync(
        CalendarAccess access,
        CalendarSyncBinding binding,
        string type,
        ErpCalendarItem record,
        CalendarSyncedEvent? mapping,
        CalendarSyncReportDto report,
        CancellationToken cancellationToken)
    {
        var hash = record.Content.Hash();

        // An event the member deleted stays deleted until the ERP record changes.
        if (mapping is not null && (string.Equals(mapping.LastSyncedHash, hash, StringComparison.Ordinal) || string.Equals(mapping.LastSyncedHash, Tombstone + hash, StringComparison.Ordinal)))
        {
            return;
        }

        var existing = mapping?.LastSyncedHash.StartsWith(Tombstone, StringComparison.Ordinal) == false ? mapping.ExternalEventId : null;
        ExternalEventRef written;
        try
        {
            written = await gateway.SaveAsync(access, existing, record.Content, cancellationToken).ConfigureAwait(false);
        }
        catch (UpstreamFailureException) when (existing is not null)
        {
            // The event is gone from the calendar and the delta did not tell yet: write it again.
            written = await gateway.SaveAsync(access, eventId: null, record.Content, cancellationToken).ConfigureAwait(false);
        }

        var target = mapping ?? new CalendarSyncedEvent { BindingId = binding.Id, EntityType = type, EntityId = record.EntityId };
        target.ExternalEventId = written.Id;
        target.ExternalEtag = written.Etag;
        target.LastSyncedHash = hash;
        target.EventEndsAt = record.Content.End;
        if (mapping is null)
        {
            target.AssignTenant(binding.TenantId);
            await events.AddAsync(target, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            events.Update(target);
        }

        report.Pushed++;
    }

    private async Task RemoveAsync(CalendarAccess access, CalendarSyncedEvent mapping, CalendarSyncReportDto report, CancellationToken cancellationToken)
    {
        if (!mapping.LastSyncedHash.StartsWith(Tombstone, StringComparison.Ordinal))
        {
            await gateway.DeleteAsync(access, mapping.ExternalEventId, cancellationToken).ConfigureAwait(false);
        }

        events.Remove(mapping);
        report.Removed++;
    }
}
