// <copyright file="SendSafetySheetsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Handles <see cref="SendSafetySheetsCommand"/>: picks the current revision of the sheet of each product (the one in the language of the
/// customer, else the first language), mails what was not sent yet and records the outcome of every revision.
/// </summary>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="noteItems">The delivery note lines.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="sheets">The safety data sheets.</param>
/// <param name="versions">The sheet revisions.</param>
/// <param name="deliveries">The delivery records.</param>
/// <param name="storage">The sheet file storage.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="clock">The clock.</param>
public sealed class SendSafetySheetsCommandHandler(
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<DeliveryNoteItem> noteItems,
    IRepository<Contact> contacts,
    IRepository<SafetyDataSheet> sheets,
    IRepository<SafetyDataSheetVersion> versions,
    IRepository<SafetyDataSheetDelivery> deliveries,
    SafetySheetFileStorage storage,
    ISafetySheetMailer mailer,
    IDateTimeProvider clock)
    : IRequestHandler<SendSafetySheetsCommand, SafetySheetSendResultDto>
{
    private const string NoEmailError = "The customer has no email address.";

    /// <inheritdoc/>
    public Task<SafetySheetSendResultDto> Handle(SendSafetySheetsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SafetySheetSendResultDto> HandleCoreAsync(SendSafetySheetsCommand command, CancellationToken cancellationToken)
    {
        var note = await deliveryNotes.GetByIdAsync(command.DeliveryNoteId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(DeliveryNote), command.DeliveryNoteId);
        var contact = await contacts.GetByIdAsync(note.ContactId, cancellationToken).ConfigureAwait(false);
        var pending = await VersionsToSendAsync(note, contact, cancellationToken).ConfigureAwait(false);
        if (pending.Count == 0)
        {
            return new SafetySheetSendResultDto(0, SafetySheetSendResultDto.NothingToSend);
        }

        var email = contact?.Email;
        if (string.IsNullOrWhiteSpace(email))
        {
            await LogAsync(note, pending, email: null, SafetyDataSheetDelivery.Skipped, NoEmailError, cancellationToken).ConfigureAwait(false);
            return new SafetySheetSendResultDto(0, SafetyDataSheetDelivery.Skipped);
        }

        try
        {
            var files = new List<SafetySheetFile>(pending.Count);
            foreach (var version in pending)
            {
                files.Add(await storage.LoadAsync(version.StoragePath, version.OriginalName, version.MimeType, cancellationToken).ConfigureAwait(false));
            }

            await mailer.SendAsync(note.DdtNumber, email, files, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is ServiceUnavailableException or EntityNotFoundException)
        {
            await LogAsync(note, pending, email, SafetyDataSheetDelivery.Failed, exception.Message, cancellationToken).ConfigureAwait(false);
            return new SafetySheetSendResultDto(0, SafetyDataSheetDelivery.Failed);
        }

        await LogAsync(note, pending, email, SafetyDataSheetDelivery.Sent, error: null, cancellationToken).ConfigureAwait(false);
        return new SafetySheetSendResultDto(pending.Count, SafetyDataSheetDelivery.Sent);
    }

    private async Task<IReadOnlyList<SafetyDataSheetVersion>> VersionsToSendAsync(DeliveryNote note, Contact? contact, CancellationToken cancellationToken)
    {
        var noteId = note.Id;
        var productIds = (await noteItems.ListAsync(i => i.DeliveryNoteId == noteId && i.ProductId != null, cancellationToken).ConfigureAwait(false))
            .Select(i => i.ProductId!.Value)
            .Distinct()
            .ToList();
        var language = contact?.DocumentLanguage?.ToLowerInvariant() ?? string.Empty;
        var current = (await sheets.ListAsync(s => productIds.Contains(s.ProductId) && s.CurrentVersionId != null, cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.ProductId)
            .Select(g => g.OrderBy(s => s.Language, StringComparer.Ordinal).ToList())
            .Select(group => group.Find(s => string.Equals(s.Language, language, StringComparison.OrdinalIgnoreCase)) ?? group[0])
            .Select(s => s.CurrentVersionId!.Value)
            .ToList();
        var alreadySent = (await deliveries.ListAsync(d => d.DeliveryNoteId == noteId && d.Status == SafetyDataSheetDelivery.Sent, cancellationToken).ConfigureAwait(false))
            .Select(d => d.SafetyDataSheetVersionId)
            .ToHashSet();
        var wanted = current.Where(id => !alreadySent.Contains(id)).ToList();
        return [.. (await versions.ListAsync(v => wanted.Contains(v.Id), cancellationToken).ConfigureAwait(false)).OrderBy(v => v.OriginalName, StringComparer.Ordinal).ThenBy(v => v.Id)];
    }

    private async Task LogAsync(DeliveryNote note, IReadOnlyList<SafetyDataSheetVersion> sent, string? email, string status, string? error, CancellationToken cancellationToken)
    {
        var noteId = note.Id;
        var existing = (await deliveries.ListAsync(d => d.DeliveryNoteId == noteId, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.SafetyDataSheetVersionId);
        foreach (var version in sent)
        {
            if (existing.TryGetValue(version.Id, out var record))
            {
                record.Record(email, status, error, clock.UtcNow);
                deliveries.Update(record);
                continue;
            }

            record = new SafetyDataSheetDelivery(note.Id, version.Id, note.ContactId);
            record.Record(email, status, error, clock.UtcNow);
            await deliveries.AddAsync(record, cancellationToken).ConfigureAwait(false);
        }
    }
}
