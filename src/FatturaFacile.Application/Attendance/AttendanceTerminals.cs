// <copyright file="AttendanceTerminals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// The kiosk tablets and the hardware badge terminals. They carry no user: the token of their site authenticates them and fixes the company,
/// and the badge of a swipe names the employee. A swipe goes through the same log as every other punch (state of the shift, closed days,
/// history chain, evaluation of the day); the position of the swipe is the site itself.
/// </summary>
/// <param name="sites">The geofence sites of every company.</param>
/// <param name="tenant">The company of the request.</param>
/// <param name="actors">The actors of the working time.</param>
/// <param name="badges">The attendance rules, where the badges are.</param>
/// <param name="profiles">The regime of the employees.</param>
/// <param name="manual">The guard of the closed days.</param>
/// <param name="recorder">The writer of the clock events.</param>
/// <param name="events">The clock events.</param>
/// <param name="details">The attendance details.</param>
/// <param name="evaluation">The evaluation of the day against the labour law.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class AttendanceTerminals(
    ICrossTenantReader<AttGeofenceSite> sites,
    ITenantProvider tenant,
    TimeActors actors,
    IRepository<AttEmployeeProfile> badges,
    AttendanceProfiles profiles,
    AttendanceManualPunches manual,
    TimeRecorder recorder,
    IRepository<ClockEvent> events,
    IRepository<AttClockDetail> details,
    AttendanceEvaluation evaluation,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    /// <summary>The status of a swipe that was written.</summary>
    public const string Accepted = "accepted";

    /// <summary>The status of a swipe that repeats one that was written.</summary>
    public const string Duplicate = "duplicate";

    /// <summary>The status of a swipe that was refused.</summary>
    public const string Rejected = "rejected";

    private const int FutureToleranceMinutes = 5;
    private const int LookBackDays = 2;
    private const string Auto = "auto";

    /// <summary>Authenticates a terminal by the token of its site and puts the request in the company of the site.</summary>
    /// <param name="token">The token, "&lt;site id&gt;.&lt;secret&gt;".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The site.</returns>
    /// <exception cref="Exceptions.UnauthenticatedException">The token is missing, unknown, revoked or wrong, or the site is inactive or deleted.</exception>
    public Task<AttGeofenceSite> AuthenticateAsync(string? token, CancellationToken cancellationToken) => AuthenticateCoreAsync(token, cancellationToken);

    /// <summary>Records the swipes of a terminal in the order of their time and judges each one on its own.</summary>
    /// <param name="site">The site of the terminal.</param>
    /// <param name="channel">The channel, a kiosk or a hardware terminal.</param>
    /// <param name="swipes">The swipes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcomes, in the order the swipes were sent.</returns>
    public Task<IReadOnlyList<AttSwipeOutcome>> SwipeAsync(AttGeofenceSite site, string channel, IReadOnlyList<AttTerminalSwipe> swipes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(site);
        ArgumentNullException.ThrowIfNull(swipes);
        return SwipeCoreAsync(site, channel, swipes, cancellationToken);
    }

    private static AttSwipeOutcome Refuse(AttTerminalSwipe swipe, string code, string message, Guid? userId) => new(
        new AttTerminalResultDto { ExternalId = swipe.ExternalId.Or(fallback: null), Status = Rejected, Code = code, EmployeeId = userId },
        message);

    private static string Digest(Guid? tenantId, Guid userId, string? kind, DateTime at, string channel, string identity)
    {
        var text = string.Create(CultureInfo.InvariantCulture, $"{tenantId:D}|{userId:D}|{kind ?? Auto}|{at:yyyy-MM-ddTHH:mm:ss}|{channel}|{identity}");
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    private static AttSwipeOutcome Written(AttTerminalSwipe swipe, Guid userId, ClockEvent punch, string status) => new(
        new AttTerminalResultDto
        {
            ExternalId = swipe.ExternalId.Or(fallback: null),
            Status = status,
            EventId = punch.Id,
            EmployeeId = userId,
            EventType = AttPunchKinds.FromEventType(punch.EventType),
        },
        Message: null);

    private async Task<IReadOnlyList<AttSwipeOutcome>> SwipeCoreAsync(AttGeofenceSite site, string channel, IReadOnlyList<AttTerminalSwipe> swipes, CancellationToken cancellationToken)
    {
        var now = TimeClock.StartOfSecond(clock.GetUtcNow().UtcDateTime);
        var ordered = swipes
            .Select((swipe, position) => (Swipe: swipe, Position: position, At: TimeClock.TryParse(swipe.OccurredAt.Or(fallback: null), out var parsed) ? TimeClock.StartOfSecond(parsed) : now))
            .OrderBy(x => x.At)
            .ThenBy(x => x.Position)
            .ToList();
        var outcomes = new AttSwipeOutcome[swipes.Count];
        foreach (var entry in ordered)
        {
            outcomes[entry.Position] = await ProcessAsync(site, channel, entry.Swipe, entry.At, cancellationToken).ConfigureAwait(false);
        }

        return outcomes;
    }

    private async Task<AttGeofenceSite> AuthenticateCoreAsync(string? token, CancellationToken cancellationToken)
    {
        if (!KioskTokens.TryParse(token, out var siteId, out var secret))
        {
            throw AttErrors.TerminalUnauthorized();
        }

        var site = (await sites.ListAsync(s => s.Id == siteId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var matches = KioskTokens.Matches(site?.KioskTokenHash, secret);
        if (site is not { TenantId: { } company } || !matches || site.IsDeleted || !site.IsActive)
        {
            throw AttErrors.TerminalUnauthorized();
        }

        tenant.SetTenant(company);
        return site;
    }

    private async Task<AttSwipeOutcome> ProcessAsync(AttGeofenceSite site, string channel, AttTerminalSwipe swipe, DateTime at, CancellationToken cancellationToken)
    {
        var badge = swipe.BadgeIdentifier.Or(fallback: null)!.Trim();
        var owner = (await badges.ListAsync(p => p.BadgeIdentifier == badge, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (owner is null)
        {
            var unknown = AttErrors.BadgeUnknown();
            return Refuse(swipe, unknown.Code, unknown.Message, userId: null);
        }

        try
        {
            return await RecordAsync(site, channel, owner.UserId, swipe, badge, at, cancellationToken).ConfigureAwait(false);
        }
        catch (DomainException refusal)
        {
            return Refuse(swipe, refusal.Code, refusal.Message, owner.UserId);
        }
    }

    private async Task<AttSwipeOutcome> RecordAsync(AttGeofenceSite site, string channel, Guid userId, AttTerminalSwipe swipe, string badge, DateTime at, CancellationToken cancellationToken)
    {
        var requested = swipe.EventType.Or(fallback: null) is { Length: > 0 } chosen ? chosen : null;
        var mode = swipe.WorkMode.Or(fallback: null) is { Length: > 0 } sent ? sent : AttWorkModes.OnSiteOffice;
        var externalId = swipe.ExternalId.Or(fallback: null);
        if (at > clock.GetUtcNow().UtcDateTime.AddMinutes(FutureToleranceMinutes))
        {
            throw AttErrors.EventInFuture();
        }

        var hash = Digest(tenant.TenantId, userId, requested, at, channel, externalId ?? badge);
        var known = (await details.ListAsync(d => d.PayloadHash == hash, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (known is not null && await events.GetByIdAsync(known.ClockEventId, cancellationToken).ConfigureAwait(false) is { } earlier)
        {
            return Written(swipe, userId, earlier, Duplicate);
        }

        var regime = await profiles.RegimeAsync(userId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(regime.RecordingMode, TimeRecordingMode.Detailed, StringComparison.Ordinal))
        {
            throw AttErrors.PunchesNotAllowed(regime.RecordingMode);
        }

        var kind = await NextKindAsync(userId, requested, at, cancellationToken).ConfigureAwait(false);
        var day = TimeClock.LocalDay(at);
        await manual.EnsureOpenAsync(userId, day, cancellationToken).ConfigureAwait(false);
        actors.ActAsTerminal(userId, "terminal:" + site.Code);
        var input = new TimeEventInput(AttPunchKinds.ToEventType(kind), AttChannels.ToSource(channel), Note: null, AttWorkModes.ToLocation(mode), WorkLocationNote: null);
        var created = await recorder.RecordAsync(userId, at, input, reason: null, cancellationToken).ConfigureAwait(false);
        await details.AddAsync(
            new AttClockDetail
            {
                ClockEventId = created.Id,
                UserId = userId,
                WorkDate = day,
                WorkMode = mode,
                Channel = channel,
                SiteId = site.Id,
                IsWithinGeofence = true,
                WifiSsidMatched = false,
                DistanceMeters = 0,
                BadgeOrDeviceIdentifier = badge,
                PayloadHash = hash,
                DeviceInfo = "terminal:" + site.Code,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await evaluation.EvaluateAsync(userId, day, cascade: true, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Written(swipe, userId, created, Accepted);
    }

    /// <summary>
    /// Reads the punch the swipe stands for: the one it asks for, or the next one of the shift. A shift that has been open for longer than the
    /// longest plausible one is a forgotten clock out and counts as closed.
    /// </summary>
    /// <param name="userId">The employee.</param>
    /// <param name="requested">The punch the employee chose, null for the next one.</param>
    /// <param name="at">The instant of the swipe.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The punch.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A later punch exists or the punch does not fit the shift.</exception>
    private async Task<string> NextKindAsync(Guid userId, string? requested, DateTime at, CancellationToken cancellationToken)
    {
        var since = at.AddDays(-LookBackDays);
        var recent = await events.ListAsync(e => e.UserId == userId && e.VoidedAt == null && e.OccurredAt >= since, cancellationToken).ConfigureAwait(false);
        if (recent.Any(e => e.OccurredAt > at))
        {
            throw AttErrors.EventOutOfOrder();
        }

        var last = recent.OrderByDescending(e => e.OccurredAt).ThenByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id).FirstOrDefault();
        var state = AttendanceManualPunches.StateOf(last);
        if (last is not null && !string.Equals(state, "Off", StringComparison.Ordinal) && (at - last.OccurredAt).TotalMinutes > AttendanceEvaluation.MaximumShiftMinutes)
        {
            state = "Off";
        }

        var kind = requested ?? (string.Equals(state, "Off", StringComparison.Ordinal) ? AttPunchKinds.ClockIn : AttPunchKinds.ClockOut);
        return AttendanceManualPunches.IsAllowed(state, AttPunchKinds.ToEventType(kind)) ? kind : throw HrErrors.TimeInvalidInState(state);
    }
}
