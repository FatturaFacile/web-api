// <copyright file="SendMeetingNoticeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Exceptions;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="SendMeetingNoticeCommand"/>.</summary>
/// <remarks>Every recipient gets one delivery row; a minor is reached through the guardian. The first send convenes the meeting.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="members">The people.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="guardianships">The guardians.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="logs">The shared delivery log.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The current company.</param>
/// <param name="roster">The participants with their names.</param>
/// <param name="texts">The localized texts.</param>
/// <param name="letters">The notice text and letters.</param>
/// <param name="dispatcher">The channel rules.</param>
/// <param name="channels">The channel settings.</param>
/// <param name="transport">The message transport.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class SendMeetingNoticeCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<AssociationGuardianship> guardianships,
    IRepository<AssociationDelivery> deliveries,
    IRepository<DeliveryLog> logs,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    MeetingRoster roster,
    MeetingTexts texts,
    MeetingLetters letters,
    CommunicationDispatcher dispatcher,
    CommunicationChannelSettings channels,
    ICommunicationTransport transport,
    ISecretProtector protector,
    ICurrentUserService currentUser,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SendMeetingNoticeCommand, IReadOnlyList<MeetingDeliveryDto>>
{
    private const int MaximumError = 1000;

    /// <inheritdoc/>
    public Task<IReadOnlyList<MeetingDeliveryDto>> Handle(SendMeetingNoticeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? AddressOf(Contact? card, bool email) => email ? card?.Email : card?.Phone;

    private async Task<IReadOnlyList<MeetingDeliveryDto>> HandleCoreAsync(SendMeetingNoticeCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        MeetingRules.EnsureEditable(meeting);
        var channel = request.Channel!;
        var selected = request.MemberIds?.ToHashSet() ?? [];
        if (string.Equals(request.Mode, "selected", StringComparison.Ordinal))
        {
            var known = await members.ListAsync(m => selected.Contains(m.Id), cancellationToken).ConfigureAwait(false);
            if (known.Count != selected.Count)
            {
                throw new ValidationException([new ValidationFailure("member_ids", "The selected value does not exist.")]);
            }
        }

        var people = await roster.ReadAsync(meeting.Id, cancellationToken).ConfigureAwait(false);
        if (people.Count == 0)
        {
            throw AssociationErrors.RuleViolation("association_governance.no_participants", "The meeting has no participants.");
        }

        var setting = await dispatcher.SettingAsync(channel, cancellationToken).ConfigureAwait(false);
        if (string.Equals(request.Mode, "unreached", StringComparison.Ordinal))
        {
            var reached = (await deliveries.ListAsync(d => d.SubjectId == meeting.Id && (d.Status == DeliveryStatuses.Sent || d.Status == AssociationDelivery.PrintedStatus), cancellationToken).ConfigureAwait(false))
                .Select(d => d.MemberId)
                .ToHashSet();
            people = [.. people.Where(p => !reached.Contains(p.MemberId))];
        }
        else if (string.Equals(request.Mode, "selected", StringComparison.Ordinal))
        {
            people = [.. people.Where(p => selected.Contains(p.MemberId))];
        }

        var bodyName = await texts.BodyAsync(meeting, cancellationToken).ConfigureAwait(false);
        var subject = await texts.TextAsync("notice_subject", $"{bodyName}: {meeting.Title}", cancellationToken, ("body", bodyName), ("title", meeting.Title)).ConfigureAwait(false);
        var lines = await letters.BodyAsync(meeting, cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var addresses = await AddressesAsync([.. people.Select(p => p.MemberId)], channel, cancellationToken).ConfigureAwait(false);
        var driver = setting?.Driver ?? CommunicationDrivers.DefaultFor(channel);
        var credentials = channels.Credentials(setting).AsReadOnly();
        var email = string.Equals(channel, CommunicationChannelCodes.Email, StringComparison.Ordinal);
        List<MeetingDeliveryDto> results = [];

        // The meeting is convened before the first message leaves, so that a broken run cannot leave it a draft.
        if (people.Count > 0 && string.Equals(meeting.Status, MeetingRules.Draft, StringComparison.Ordinal))
        {
            meeting.Status = MeetingRules.Convened;
            meeting.ConvenedAt = timeProvider.GetUtcNow().UtcDateTime;
            meetings.Update(meeting);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var person in people)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var recipient = addresses.GetValueOrDefault(person.MemberId);
            var delivery = new AssociationDelivery
            {
                SubjectType = AssociationDelivery.MeetingNoticeSubject,
                SubjectId = meeting.Id,
                MemberId = person.MemberId,
                Channel = channel,
                RecipientProtected = string.IsNullOrWhiteSpace(recipient) ? null : protector.Protect(recipient),
                Driver = driver,
                Status = AssociationDelivery.NoRecipientStatus,
                SentBy = currentUser.UserId,
                AttemptedAt = timeProvider.GetUtcNow().UtcDateTime,
            };
            if (!string.IsNullOrWhiteSpace(recipient))
            {
                var attachment = email ? new TransportAttachment("notice.pdf", "application/pdf", MeetingLetters.Render(tenant?.Name ?? string.Empty, [person.Name], lines)) : null;
                var outcome = await transport.SendAsync(
                    new TransportMessage(driver, channel, recipient, subject, string.Join('\n', lines), credentials, attachment),
                    cancellationToken).ConfigureAwait(false);
                delivery.Status = outcome.Status;
                delivery.ProviderReference = outcome.Reference;
                delivery.Error = outcome.Error is { Length: > MaximumError } error ? error[..MaximumError] : outcome.Error;

                // The address stays out of the shared delivery log: the person is referred to by identifier.
                await logs.AddAsync(
                    new DeliveryLog
                    {
                        Channel = channel,
                        Driver = driver,
                        DocumentType = "assoc_meeting_notice",
                        DocumentId = meeting.Id,
                        Recipient = $"#{person.MemberId}",
                        Status = delivery.Status,
                        SentBy = currentUser.UserId,
                    },
                    CancellationToken.None).ConfigureAwait(false);
            }

            await deliveries.AddAsync(delivery, CancellationToken.None).ConfigureAwait(false);

            // The message may already be out: its proof is written even when the client has gone away.
            _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
            results.Add(new MeetingDeliveryDto(
                delivery.Id,
                delivery.SubjectType,
                delivery.SubjectId,
                delivery.MemberId,
                delivery.Channel,
                recipient,
                delivery.Driver,
                delivery.Status,
                delivery.ProviderReference,
                delivery.Error,
                delivery.SentBy,
                delivery.AttemptedAt));
        }

        return results;
    }

    private async Task<Dictionary<Guid, string?>> AddressesAsync(List<Guid> memberIds, string channel, CancellationToken cancellationToken)
    {
        if (memberIds.Count == 0 || string.Equals(channel, CommunicationChannelCodes.Telegram, StringComparison.Ordinal))
        {
            return [];
        }

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var people = await members.ListAsync(m => memberIds.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var minors = people.Where(m => m.IsMinor(protector, today)).Select(m => m.Id).ToHashSet();
        var links = minors.Count == 0
            ? []
            : await guardianships.ListAsync(g => minors.Contains(g.MinorMemberId), cancellationToken).ConfigureAwait(false);
        var guardians = links
            .Where(g => g.IsActiveOn(today))
            .GroupBy(g => g.MinorMemberId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.IsPrimary).First().GuardianContactId);
        var targets = people.ToDictionary(m => m.Id, m => guardians.GetValueOrDefault(m.Id, m.ContactId));
        var contactIds = targets.Values.Distinct().ToList();
        var cards = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var email = string.Equals(channel, CommunicationChannelCodes.Email, StringComparison.Ordinal);
        return targets.ToDictionary(
            t => t.Key,
            t => AddressOf(cards.GetValueOrDefault(t.Value), email));
    }
}
