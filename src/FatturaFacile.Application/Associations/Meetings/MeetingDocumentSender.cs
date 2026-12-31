// <copyright file="MeetingDocumentSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Sends a notice or minutes to people and records the proof of every attempt.</summary>
/// <param name="members">The people.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="guardianships">The guardians, who receive for minors.</param>
/// <param name="deliveries">The delivery attempts.</param>
/// <param name="logs">The shared delivery log.</param>
/// <param name="dispatcher">The channel settings reader.</param>
/// <param name="channels">The credentials of the channels.</param>
/// <param name="transport">The transport.</param>
/// <param name="protector">The field protection.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class MeetingDocumentSender(
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<AssociationGuardianship> guardianships,
    IRepository<AssociationDelivery> deliveries,
    IRepository<DeliveryLog> logs,
    CommunicationDispatcher dispatcher,
    CommunicationChannelSettings channels,
    ICommunicationTransport transport,
    ISecretProtector protector,
    ICurrentUserService currentUser,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
{
    /// <summary>The mode that sends to a selection of people.</summary>
    public const string SelectedMode = "selected";

    /// <summary>The largest selection.</summary>
    public const int MaximumSelection = 5000;

    private const string UnreachedMode = "unreached";

    private const int MaximumError = 1000;

    private static readonly string[] Modes = ["all", UnreachedMode, SelectedMode];

    /// <summary>Tells whether a channel can carry a document; letters are printed, not sent.</summary>
    /// <param name="channel">The channel.</param>
    /// <returns><see langword="true"/> when it can.</returns>
    public static bool IsChannel(string? channel) => channel is not null && CommunicationChannelCodes.All.Contains(channel, StringComparer.Ordinal);

    /// <summary>Tells whether a mode exists.</summary>
    /// <param name="mode">The mode.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public static bool IsMode(string? mode) => Modes.Contains(mode, StringComparer.Ordinal);

    /// <summary>Refuses a disabled channel before anything changes.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureChannelAsync(string channel, CancellationToken cancellationToken) => dispatcher.SettingAsync(channel, cancellationToken);

    /// <summary>Applies the mode to the participants of a meeting.</summary>
    /// <param name="subjectId">The delivered record.</param>
    /// <param name="people">The participants.</param>
    /// <param name="mode">The mode.</param>
    /// <param name="memberIds">The selection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipients.</returns>
    /// <exception cref="ValidationException">A selected person does not exist.</exception>
    public Task<IReadOnlyList<MeetingRosterEntryDto>> SelectAsync(Guid subjectId, IReadOnlyList<MeetingRosterEntryDto> people, string mode, IReadOnlyList<Guid>? memberIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(people);
        ArgumentNullException.ThrowIfNull(mode);
        return SelectCoreAsync(subjectId, people, mode, memberIds, cancellationToken);
    }

    /// <summary>Sends the document; each attempt is saved at once.</summary>
    /// <param name="message">The document.</param>
    /// <param name="people">The recipients.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The attempts.</returns>
    public Task<IReadOnlyList<MeetingDeliveryDto>> SendAsync(MeetingDocumentMessage message, IReadOnlyList<MeetingRosterEntryDto> people, string channel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(people);
        ArgumentNullException.ThrowIfNull(channel);
        return SendCoreAsync(message, people, channel, cancellationToken);
    }

    private static string? AddressOf(Contact? card, bool email) => email ? card?.Email : card?.Phone;

    private async Task<IReadOnlyList<MeetingRosterEntryDto>> SelectCoreAsync(Guid subjectId, IReadOnlyList<MeetingRosterEntryDto> people, string mode, IReadOnlyList<Guid>? memberIds, CancellationToken cancellationToken)
    {
        if (string.Equals(mode, SelectedMode, StringComparison.Ordinal))
        {
            var selected = memberIds?.ToHashSet() ?? [];
            var known = await members.ListAsync(m => selected.Contains(m.Id), cancellationToken).ConfigureAwait(false);
            return known.Count == selected.Count
                ? [.. people.Where(p => selected.Contains(p.MemberId))]
                : throw new ValidationException([new ValidationFailure("member_ids", "The selected value does not exist.")]);
        }

        if (!string.Equals(mode, UnreachedMode, StringComparison.Ordinal))
        {
            return people;
        }

        var reached = (await deliveries.ListAsync(d => d.SubjectId == subjectId && (d.Status == DeliveryStatuses.Sent || d.Status == AssociationDelivery.PrintedStatus), cancellationToken).ConfigureAwait(false))
            .Select(d => d.MemberId)
            .ToHashSet();
        return [.. people.Where(p => !reached.Contains(p.MemberId))];
    }

    private async Task<IReadOnlyList<MeetingDeliveryDto>> SendCoreAsync(MeetingDocumentMessage message, IReadOnlyList<MeetingRosterEntryDto> people, string channel, CancellationToken cancellationToken)
    {
        var setting = await dispatcher.SettingAsync(channel, cancellationToken).ConfigureAwait(false);
        var addresses = await AddressesAsync([.. people.Select(p => p.MemberId)], channel, cancellationToken).ConfigureAwait(false);
        var driver = setting?.Driver ?? CommunicationDrivers.DefaultFor(channel);
        var credentials = channels.Credentials(setting).AsReadOnly();
        var email = string.Equals(channel, CommunicationChannelCodes.Email, StringComparison.Ordinal);
        List<MeetingDeliveryDto> results = [];
        foreach (var person in people)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var recipient = addresses.GetValueOrDefault(person.MemberId);
            var delivery = new AssociationDelivery
            {
                SubjectType = message.SubjectType,
                SubjectId = message.SubjectId,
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
                var attachment = email ? message.Attachment(person.Name) : null;
                var outcome = await transport.SendAsync(
                    new TransportMessage(driver, channel, recipient, message.Subject, message.Body, credentials, attachment),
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
                        DocumentType = message.LogDocumentType,
                        DocumentId = message.SubjectId,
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
