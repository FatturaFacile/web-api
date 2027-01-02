// <copyright file="EfCrmContactReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Merges;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Crm;

/// <summary>
/// Applies a contact merge to the columns of <see cref="CrmContactReferenceCatalog"/> and to the CRM activities of the
/// contact. The statements run in the transaction of the caller.
/// </summary>
/// <param name="context">The database context.</param>
/// <param name="clock">The clock.</param>
public sealed class EfCrmContactReferences(ApplicationDbContext context, IDateTimeProvider clock) : ICrmContactReferences
{
    /// <inheritdoc/>
    [SuppressMessage("Design", "MA0054:Embed the caught exception as innerException", Justification = "The provider message would reach the caller; the code says what happened.")]
    public async Task<CrmContactReferenceMoves> MoveAsync(Guid fromContactId, Guid toContactId, CancellationToken cancellationToken)
    {
        var tenant = context.CurrentTenantId ?? throw new InvalidOperationException("A contact merge needs an active tenant.");
        var repointed = new Dictionary<string, int>(StringComparer.Ordinal);
        var retained = new Dictionary<string, int>(StringComparer.Ordinal);
        var current = string.Empty;
        try
        {
            await KeepOneDefaultAsync(tenant, fromContactId, toContactId, cancellationToken).ConfigureAwait(false);
            await KeepOptOutsAsync(tenant, fromContactId, toContactId, cancellationToken).ConfigureAwait(false);
            await KeepOneEnrollmentAsync(tenant, fromContactId, toContactId, cancellationToken).ConfigureAwait(false);
            foreach (var reference in CrmContactReferenceCatalog.All)
            {
                var type = context.Model.FindEntityType(reference.Entity)!;
                current = type.GetTableName()!;
                var name = $"{current}.{type.FindProperty(reference.Property)!.GetColumnName()}";
                var (moved, kept) = await reference.ApplyAsync(context, fromContactId, toContactId, cancellationToken).ConfigureAwait(false);
                Count(repointed, name, moved);
                Count(retained, name, kept);
            }

            current = "crm_activities";
            var activities = await context.Set<CrmActivity>()
                .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
                .Where(a => a.TenantId == tenant && a.RelatedType == CrmRelatedTypes.Contact && a.RelatedId == fromContactId)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.RelatedId, toContactId), cancellationToken)
                .ConfigureAwait(false);
            Count(repointed, "crm_activities.related_id", activities);
        }
        catch (DbException exception)
        {
            // A constraint refuses the move: the whole merge is rolled back.
            throw new ConflictException("crm_merge_blocked", $"The contacts cannot be merged: a record of {current} cannot be moved ({exception.GetType().Name}).");
        }

        return new CrmContactReferenceMoves(repointed, retained);
    }

    private static void Count(Dictionary<string, int> counts, string name, int rows)
    {
        if (rows > 0)
        {
            counts[name] = rows;
        }
    }

    private async Task KeepOneDefaultAsync(Guid tenant, Guid from, Guid to, CancellationToken cancellationToken)
    {
        // The remaining contact keeps its own default address of each type and its own primary person.
        const bool secondary = false;
        var addresses = context.Set<ContactAddress>().Where(a => a.TenantId == tenant);
        _ = await addresses
            .Where(a => a.ContactId == from && a.IsDefault && addresses.Any(o => o.ContactId == to && o.IsDefault && o.Type == a.Type))
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsDefault, secondary), cancellationToken)
            .ConfigureAwait(false);

        var persons = context.Set<ContactPerson>().Where(p => p.TenantId == tenant);
        _ = await persons
            .Where(p => p.ContactId == from && p.IsPrimary && persons.Any(o => o.ContactId == to && o.IsPrimary))
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsPrimary, secondary), cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task KeepOneEnrollmentAsync(Guid tenant, Guid from, Guid to, CancellationToken cancellationToken)
    {
        // Two active enrolments in one sequence would write to the same person twice: the merged contact's one ends here.
        const string exited = CrmEnrollmentStatuses.Exited;
        const string reason = "contact_merged";
        DateTime? nextRun = null;
        DateTime? finishedAt = clock.UtcNow;
        var enrollments = context.Set<CrmAutomationEnrollment>().Where(e => e.TenantId == tenant);
        _ = await enrollments
            .Where(e => e.ContactId == from && e.Status == CrmEnrollmentStatuses.Active
                && enrollments.Any(o => o.ContactId == to && o.Status == CrmEnrollmentStatuses.Active && o.SequenceId == e.SequenceId))
            .ExecuteUpdateAsync(
                s => s.SetProperty(e => e.Status, exited)
                    .SetProperty(e => e.ExitReason, reason)
                    .SetProperty(e => e.NextRunAt, nextRun)
                    .SetProperty(e => e.FinishedAt, finishedAt),
                cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task KeepOptOutsAsync(Guid tenant, Guid from, Guid to, CancellationToken cancellationToken)
    {
        // An opt-out of either contact stays: a merge never turns messaging back on.
        const bool optedOut = true;
        var preferences = context.Set<ContactChannelPreference>().Where(p => p.TenantId == tenant);
        _ = await preferences
            .Where(p => p.ContactId == to && !p.IsOptedOut && preferences.Any(o => o.ContactId == from && o.IsOptedOut && o.Channel == p.Channel))
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsOptedOut, optedOut), cancellationToken)
            .ConfigureAwait(false);
    }
}
