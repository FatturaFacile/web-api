// <copyright file="DetractorFollowUp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// What a new recovery case asks of people: the CRM task to call the customer and the in-app alerts of its owners.
/// </summary>
/// <param name="activities">The CRM activities.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="notifications">The in-app notifications.</param>
/// <param name="translator">The translator.</param>
public sealed class DetractorFollowUp(
    IRepository<CrmActivity> activities,
    IRepository<Contact> contacts,
    IRepository<UserNotification> notifications,
    ITranslator translator)
{
    private const int SubjectMaxLength = 200;

    /// <summary>Adds the follow-up task.</summary>
    /// <param name="recovery">The case.</param>
    /// <param name="account">The CRM account of the customer.</param>
    /// <param name="locale">The locale of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task identifier.</returns>
    public Task<Guid> AddTaskAsync(DetractorRecoveryCase recovery, CrmAccount? account, string locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recovery);
        return AddTaskCoreAsync(recovery, account, locale, cancellationToken);
    }

    /// <summary>Alerts the account manager and the support lead.</summary>
    /// <param name="recovery">The case.</param>
    /// <param name="score">The score.</param>
    /// <param name="locale">The locale of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task NotifyAsync(DetractorRecoveryCase recovery, int score, string locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recovery);
        return NotifyCoreAsync(recovery, score, locale, cancellationToken);
    }

    private async Task<string> TextAsync(string key, string locale, IReadOnlyDictionary<string, object?> values, CancellationToken cancellationToken)
    {
        var qualified = "SURVEY." + key;
        return await translator.TranslateAsync(qualified, LocaleCode.ResolveBestMatch(locale), values, cancellationToken).ConfigureAwait(false) ?? qualified;
    }

    private async Task<Guid> AddTaskCoreAsync(DetractorRecoveryCase recovery, CrmAccount? account, string locale, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(recovery.CustomerId, cancellationToken).ConfigureAwait(false);
        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["customer"] = contact?.DisplayName ?? string.Empty };
        var subject = await TextAsync("CRM_TASK_SUBJECT", locale, values, cancellationToken).ConfigureAwait(false);
        var task = new CrmActivity
        {
            Subject = subject.Length > SubjectMaxLength ? subject[..SubjectMaxLength] : subject,
            Type = CrmActivityTypes.Task,
            Status = CrmActivityStatuses.Pending,
            Priority = recovery.Priority,
            DueDate = recovery.SlaDueAt,
            AssignedUserId = recovery.AssignedAccountManagerId ?? recovery.AssignedSupportLeadId,
            RelatedType = account is null ? CrmRelatedTypes.Contact : CrmRelatedTypes.Account,
            RelatedId = account?.Id ?? recovery.CustomerId,
        };
        task.AssignTenant(recovery.TenantId);
        await activities.AddAsync(task, cancellationToken).ConfigureAwait(false);
        return task.Id;
    }

    private async Task NotifyCoreAsync(DetractorRecoveryCase recovery, int score, string locale, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["score"] = score.ToString(CultureInfo.InvariantCulture) };
        var title = await TextAsync("NOTIFY_TITLE", locale, values, cancellationToken).ConfigureAwait(false);
        var body = await TextAsync("NOTIFY_BODY", locale, values, cancellationToken).ConfigureAwait(false);
        foreach (var userId in new[] { recovery.AssignedAccountManagerId, recovery.AssignedSupportLeadId }.OfType<Guid>().Distinct())
        {
            var notification = new UserNotification
            {
                UserId = userId,
                Type = "detractor_recovery_opened",
                Category = "customer_satisfaction",
                Title = title,
                Body = body,
                Url = "/customer-satisfaction/recovery",
            };
            notification.AssignTenant(recovery.TenantId);
            await notifications.AddAsync(notification, cancellationToken).ConfigureAwait(false);
        }
    }
}
