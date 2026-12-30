// <copyright file="EscalateCertifiedMessagesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="EscalateCertifiedMessagesCommand"/>: one level after each 24 hours up to three, and at once when a
/// deadline is critical or expired. Taking charge of the message stops it.
/// </summary>
/// <param name="messages">The messages.</param>
/// <param name="deadlines">The deadlines.</param>
/// <param name="urgency">The urgency of the deadlines.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenant">The active company.</param>
/// <param name="dispatcher">The notification dispatcher.</param>
/// <param name="translator">The translator.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The log.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one escalation, injected.")]
public sealed partial class EscalateCertifiedMessagesCommandHandler(
    IRepository<CertifiedMessage> messages,
    IRepository<LegalDeadline> deadlines,
    DeadlineService urgency,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenant,
    NotificationDispatcher dispatcher,
    ITranslator translator,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    ILogger<EscalateCertifiedMessagesCommandHandler> logger)
    : IRequestHandler<EscalateCertifiedMessagesCommand, int>
{
    private const int MaxLevel = 3;

    private const int HoursPerLevel = 24;

    /// <inheritdoc/>
    public async Task<int> Handle(EscalateCertifiedMessagesCommand request, CancellationToken cancellationToken)
    {
        await urgency.RefreshAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
#pragma warning disable S1067 // One predicate translated to SQL.
        var candidates = await messages.ListAsync(
            m => m.Direction == CertifiedMailVocabulary.Inbound && m.AcknowledgedAt == null && m.EscalationLevel < MaxLevel
                && (m.ActCategory != CertifiedMailVocabulary.OrdinaryCommunication || m.NextDueAt != null),
            cancellationToken).ConfigureAwait(false);
#pragma warning restore S1067
        var due = candidates
            .Where(m => CertifiedMailVocabulary.OpenTriage.Contains(m.TriageStatus, StringComparer.Ordinal))
            .Select(m => (Message: m, Level: LevelOf(m)))
            .Where(x => x.Level > x.Message.EscalationLevel)
            .ToList();
        if (due.Count == 0)
        {
            return 0;
        }

        var tenantId = tenant.TenantId;
        var managers = (await memberships
                .ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null && (m.Role == TenantRoles.Owner || m.Role == TenantRoles.Admin), cancellationToken)
                .ConfigureAwait(false))
            .Select(m => m.UserId)
            .ToList();
        foreach (var (message, level) in due)
        {
            var now = clock.UtcNow;
            message.EscalationLevel = level;
            message.EscalatedAt = now;
            messages.Update(message);
            var open = await deadlines.ListAsync(
                d => d.MessageId == message.Id && d.Status == CertifiedMailVocabulary.DeadlineOpen,
                cancellationToken).ConfigureAwait(false);
            foreach (var deadline in open)
            {
                deadline.EscalationLevel = level;
                deadline.EscalatedAt = now;
                deadlines.Update(deadline);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await NotifyAsync(message, level, managers, cancellationToken).ConfigureAwait(false);
        }

        return due.Count;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The escalation of certified message {MessageId} could not be notified")]
    private static partial void LogNotNotified(ILogger logger, Exception exception, Guid messageId);

    private int LevelOf(CertifiedMessage message)
    {
        var now = clock.UtcNow;
        var hours = (now - (message.ReceivedAt ?? message.CreatedAt ?? now)).TotalHours;
        var level = Math.Clamp((int)Math.Floor(hours / HoursPerLevel), 0, MaxLevel);
        var urgent = string.Equals(message.UrgencyLevel, UrgencyLevels.CriticalRed, StringComparison.Ordinal)
            || string.Equals(message.UrgencyLevel, UrgencyLevels.ExpiredBlack, StringComparison.Ordinal);
        return urgent ? Math.Max(level, 1) : level;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The escalation is saved: a failed notification must not stop the others.")]
    private async Task NotifyAsync(CertifiedMessage message, int level, List<Guid> managers, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["subject"] = message.Subject ?? string.Empty, ["level"] = level };
        var title = await translator.TranslateAsync("certifiedMail.server.escalationTitle", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? "Certified message not taken in charge";
        var body = await translator.TranslateAsync("certifiedMail.server.escalationBody", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? string.Create(CultureInfo.InvariantCulture, $"Nobody has taken charge of \"{message.Subject}\" (escalation level {level}).");
        foreach (var userId in managers)
        {
            try
            {
                var dispatch = new NotificationDispatch(userId, "certified_message_escalated", "general", title, body, $"/certified-mail/messages/{message.Id}");
                await dispatcher.DispatchAsync(dispatch, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogNotNotified(logger, exception, message.Id);
            }
        }
    }
}
