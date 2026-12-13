// <copyright file="SddNoticeSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Gives and records the advance notice of a direct debit.</summary>
/// <param name="notices">The notices.</param>
/// <param name="contacts">The customers.</param>
/// <param name="translator">The translations.</param>
/// <param name="mailer">The mail transport.</param>
/// <param name="clock">The clock.</param>
public sealed class SddNoticeSender(
    IRepository<SddPreNotification> notices,
    IRepository<Contact> contacts,
    ITranslator translator,
    ISddPreNotificationMailer mailer,
    IDateTimeProvider clock)
{
    private const int ErrorMaxLength = 255;

    /// <summary>Gets a value saying whether the notice period can still be respected today.</summary>
    /// <param name="mandate">The mandate.</param>
    /// <param name="date">The collection date.</param>
    /// <returns>True when in time.</returns>
    public bool IsInTime(SddMandate mandate, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(mandate);
        return DateOnly.FromDateTime(clock.UtcNow).AddDays(mandate.NoticeDays) <= date;
    }

    /// <summary>Sends and records one notice (not saved).</summary>
    /// <param name="mandate">The mandate.</param>
    /// <param name="item">The receivable.</param>
    /// <param name="date">The collection date.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The notice period can no longer be respected.</exception>
    public Task<SddPreNotification> SendAsync(SddMandate mandate, ReceivableOpenItem item, DateOnly date, string channel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mandate);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentException.ThrowIfNullOrWhiteSpace(channel);
        return IsInTime(mandate, date)
            ? SendCoreAsync(mandate, item, date, channel, cancellationToken)
            : throw SddCollectionErrors.NoticeTooLate(mandate.NoticeDays);
    }

    private async Task<SddPreNotification> SendCoreAsync(SddMandate mandate, ReceivableOpenItem item, DateOnly date, string channel, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["amount"] = item.OpenAmount.ToString("F2", CultureInfo.InvariantCulture) + " " + item.Currency,
            ["date"] = date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            ["reference"] = mandate.MandateReference,
            ["document"] = item.DocumentNumber ?? string.Empty,
        };
        var body = await translator.TranslateAsync("treasury.sdd.prenotification_body", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? $"SEPA direct debit {parameters["amount"]} on {parameters["date"]}, mandate {mandate.MandateReference}.";
        var notice = new SddPreNotification
        {
            MandateId = mandate.Id,
            ReceivableItemId = item.Id,
            MandateReference = mandate.MandateReference,
            Amount = item.OpenAmount,
            Currency = item.Currency,
            CollectionDate = date,
            Channel = channel,
            NoticeDays = mandate.NoticeDays,
            Body = body,
            NotifiedAt = clock.UtcNow,
        };

        if (string.Equals(channel, SddNoticeChannels.Email, StringComparison.Ordinal))
        {
            var contact = await contacts.GetByIdAsync(item.CustomerId, cancellationToken).ConfigureAwait(false);
            notice.Recipient = contact?.Email;
            var subject = await translator.TranslateAsync("treasury.sdd.prenotification_subject", locale: null, parameters, cancellationToken).ConfigureAwait(false)
                ?? mandate.MandateReference;
            notice.Error = await DeliverAsync(notice.Recipient, subject, body, cancellationToken).ConfigureAwait(false);
            notice.Status = notice.Error is null ? SddNoticeStatuses.Sent : SddNoticeStatuses.Failed;
        }

        await notices.AddAsync(notice, cancellationToken).ConfigureAwait(false);
        return notice;
    }

    private async Task<string?> DeliverAsync(string? recipient, string subject, string body, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(recipient))
        {
            return await translator.TranslateAsync("treasury.sdd.no_email", locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
                ?? "The customer has no e-mail address.";
        }

        try
        {
            await mailer.SendAsync(recipient, subject, body, cancellationToken).ConfigureAwait(false);
            return null;
        }
        catch (ServiceUnavailableException exception)
        {
            return exception.Message.Length <= ErrorMaxLength ? exception.Message : exception.Message[..ErrorMaxLength];
        }
    }
}
