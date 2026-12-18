// <copyright file="ImportTimePunchesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>
/// Handles <see cref="ImportTimePunchesCommand"/>. Every punch goes through the audited record path with its real time; a
/// sequence that makes no sense shows up as an anomaly in the report, as for any record entered after the fact. Only the
/// owners and administrators of the company import punches.
/// </summary>
/// <param name="actors">The actors.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="booker">The meal booker.</param>
/// <param name="imports">The imported punches.</param>
/// <param name="badges">The badges.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportTimePunchesCommandHandler(
    TimeActors actors,
    TimeRecorder recorder,
    MealBooker booker,
    IRepository<PunchImport> imports,
    IRepository<TimeBadge> badges,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenant,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ImportTimePunchesCommand, PunchImportResultDto>
{
    private const string DefaultMeal = "lunch";

    private const int LookupChunk = 500;

    /// <inheritdoc/>
    public Task<PunchImportResultDto> Handle(ImportTimePunchesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PunchImportResultDto> HandleCoreAsync(ImportTimePunchesCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var reader = request.ReaderId.Value!;
        var source = request.Source.Or(fallback: null) ?? ClockSources.Terminal;
        var punches = request.Punches.Value!;
        var known = await KnownAsync(reader, punches, cancellationToken).ConfigureAwait(false);
        var members = new Dictionary<Guid, bool>();
        var now = clock.GetUtcNow().UtcDateTime;
        var accepted = 0;
        var duplicates = 0;
        List<PunchRejectionDto> rejected = [];
        foreach (var punch in punches)
        {
            var externalId = punch.ExternalId.Value!;
            if (known.Contains(externalId))
            {
                duplicates++;
                continue;
            }

            var userId = await ResolveAsync(punch, members, cancellationToken).ConfigureAwait(false);
            _ = TimeClock.TryParse(punch.OccurredAt.Value, out var occurredAt);
            if (userId is null)
            {
                rejected.Add(new PunchRejectionDto(externalId, "Unknown badge or employee."));
                continue;
            }

            if (occurredAt > now)
            {
                rejected.Add(new PunchRejectionDto(externalId, "Punch in the future."));
                continue;
            }

            try
            {
                await StoreAsync(reader, source, punch, userId.Value, occurredAt, now, cancellationToken).ConfigureAwait(false);
                _ = known.Add(externalId);
                accepted++;
            }
            catch (ConflictException)
            {
                rejected.Add(new PunchRejectionDto(externalId, "The month of the punch is closed."));
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PunchImportResultDto(accepted, duplicates, rejected);
    }

    private async Task<HashSet<string>> KnownAsync(string reader, IReadOnlyList<PunchInput> punches, CancellationToken cancellationToken)
    {
        var known = new HashSet<string>(StringComparer.Ordinal);
        foreach (var chunk in punches.Select(x => x.ExternalId.Value).Distinct(StringComparer.Ordinal).Chunk(LookupChunk))
        {
            var ids = chunk;
            foreach (var row in await imports.ListAsync(x => x.ReaderId == reader && ids.Contains(x.ExternalId), cancellationToken).ConfigureAwait(false))
            {
                _ = known.Add(row.ExternalId);
            }
        }

        return known;
    }

    private async Task<Guid?> ResolveAsync(PunchInput punch, Dictionary<Guid, bool> members, CancellationToken cancellationToken)
    {
        var userId = punch.EmployeeId.Or(fallback: null);
        if (userId is null)
        {
            var code = punch.BadgeCode.Or(fallback: null) ?? string.Empty;
            userId = (await badges.ListAsync(x => x.BadgeCode == code && x.IsActive, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.UserId;
        }

        if (userId is not { } id)
        {
            return null;
        }

        if (!members.TryGetValue(id, out var isMember))
        {
            var company = tenant.TenantId;
            isMember = (await memberships.ListAsync(x => x.TenantId == company && x.UserId == id, cancellationToken).ConfigureAwait(false)).Count > 0;
            members[id] = isMember;
        }

        return isMember ? id : null;
    }

    private async Task StoreAsync(string reader, string source, PunchInput punch, Guid userId, DateTime occurredAt, DateTime now, CancellationToken cancellationToken)
    {
        Guid? eventId = null;
        Guid? mealId = null;
        if (string.Equals(punch.PunchType.Value, PunchInput.MealPunch, StringComparison.Ordinal))
        {
            mealId = (await booker.BookAsync(userId, occurredAt, punch.MealType.Or(fallback: null) ?? DefaultMeal, source, note: null, cancellationToken).ConfigureAwait(false)).Id;
        }
        else
        {
            var recorded = await recorder.RecordAsync(userId, occurredAt, new TimeEventInput(punch.PunchType.Value!, source, Note: null, WorkLocation: null, WorkLocationNote: null), $"Imported from reader {reader}", cancellationToken).ConfigureAwait(false);
            eventId = recorded.Id;
        }

        await imports.AddAsync(
            new PunchImport { ReaderId = reader, ExternalId = punch.ExternalId.Value!, UserId = userId, ClockEventId = eventId, MealBookingId = mealId, ImportedAt = now },
            cancellationToken).ConfigureAwait(false);
    }
}
