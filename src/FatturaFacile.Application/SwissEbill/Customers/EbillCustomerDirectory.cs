// <copyright file="EbillCustomerDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Participants;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// Keeps the eBill columns of the customers in step with the participant directory.
/// </summary>
/// <param name="directory">The participant directory.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EbillCustomerDirectory(
    ParticipantDirectory directory,
    IRepository<Contact> contacts,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Gets what a contact can be looked up by, in order: participant id, UID, email, QR-IBAN and IBAN.
    /// </summary>
    /// <param name="contact">The contact.</param>
    /// <returns>The criteria.</returns>
    public static IReadOnlyList<ParticipantLookupCriteria> CriteriaFor(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        (string Type, string? Value)[] known =
        [
            (EbillLookupTypes.ParticipantId, contact.EbillRecipientId),
            (EbillLookupTypes.Uid, contact.UidNumber),
            (EbillLookupTypes.Email, contact.Email),
            (EbillLookupTypes.Iban, contact.QrIban),
            (EbillLookupTypes.Iban, contact.Iban),
        ];
        return
        [
            .. known
                .Where(k => !string.IsNullOrWhiteSpace(k.Value))
                .Select(k => ParticipantLookupCriteria.Create(k.Type, k.Value!))
                .OfType<ParticipantLookupCriteria>(),
        ];
    }

    /// <summary>
    /// Gets a tracked contact of the active tenant.
    /// </summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contact.</returns>
    /// <exception cref="EntityNotFoundException">It does not exist.</exception>
    public async Task<Contact> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return contact is { IsDeleted: false } ? contact : throw EntityNotFoundException.For(nameof(Contact), id);
    }

    /// <summary>
    /// Verifies a contact: the first hit wins and no hit marks it as not enrolled. A gateway failure is thrown, never
    /// recorded as "not enrolled".
    /// </summary>
    /// <param name="contact">The tracked contact.</param>
    /// <param name="forceRefresh">Whether cached answers are ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matched entry.</returns>
    public async Task<ParticipantRecord?> SyncAsync(Contact contact, bool forceRefresh, CancellationToken cancellationToken)
    {
        ParticipantRecord? record = null;
        foreach (var criteria in CriteriaFor(contact))
        {
            record = await directory.LookupAsync(criteria, forceRefresh, cancellationToken).ConfigureAwait(false);
            if (record is not null)
            {
                break;
            }
        }

        if (record is null)
        {
            contact.RecordEbillDirectory(recipientId: null, EbillParticipantStatuses.NotEnrolled, channelType: null, clock.UtcNow);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await LinkAsync(contact, record, cancellationToken).ConfigureAwait(false);
        }

        return record;
    }

    /// <summary>
    /// Stores a directory entry on a contact.
    /// </summary>
    /// <param name="contact">The tracked contact.</param>
    /// <param name="record">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the contact is saved.</returns>
    public Task LinkAsync(Contact contact, ParticipantRecord record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contact);
        ArgumentNullException.ThrowIfNull(record);
        return LinkCoreAsync(contact, record, cancellationToken);
    }

    private async Task LinkCoreAsync(Contact contact, ParticipantRecord record, CancellationToken cancellationToken)
    {
        contact.RecordEbillDirectory(record.ParticipantId, record.Status, record.ChannelType, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
