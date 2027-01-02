// <copyright file="DetractorRecovery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Opens the recovery case of a detractor: the SLA, the account manager and the support lead, the CRM follow-up task, the churn
/// risk of the account and the in-app alerts. Nothing is saved here: the caller saves everything together with the answer.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="accounts">The CRM accounts.</param>
/// <param name="activities">The CRM activities.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="notifications">The in-app notifications.</param>
/// <param name="tenants">The companies.</param>
/// <param name="translator">The translator.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="clock">The clock.</param>
public sealed class DetractorRecovery(
    IRepository<DetractorRecoveryCase> cases,
    IRepository<CrmAccount> accounts,
    IRepository<CrmActivity> activities,
    IRepository<Contact> contacts,
    IRepository<TenantMembership> memberships,
    IRepository<UserNotification> notifications,
    IRepository<Tenant> tenants,
    ITranslator translator,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock)
{
    private static readonly string[] SupportLeadRoles = ["support_manager", "operations_manager"];

    private static readonly string[] RiskScale = [CrmRiskLevels.Low, CrmRiskLevels.Medium, CrmRiskLevels.High, CrmRiskLevels.Critical];

    /// <summary>Opens the case of an answer.</summary>
    /// <param name="response">The detractor answer.</param>
    /// <param name="template">Its rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new case.</returns>
    public Task<DetractorRecoveryCase> OpenAsync(SurveyResponse response, SurveyTemplate template, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentNullException.ThrowIfNull(template);
        return OpenCoreAsync(response, template, cancellationToken);
    }

    private static void RaiseChurnRisk(CrmAccount account, DetractorRecoveryCase recovery, string minimum)
    {
        var previous = string.IsNullOrEmpty(account.ChurnRisk) ? CrmRiskLevels.Low : account.ChurnRisk;
        var raise = Array.IndexOf(RiskScale, minimum) > Array.IndexOf(RiskScale, previous);
        recovery.PreviousChurnRisk = previous;
        recovery.NewChurnRisk = raise ? minimum : previous;
        recovery.ChurnRiskUpdated = raise;
        account.ChurnRisk = recovery.NewChurnRisk;
    }

    private async Task<string> TextAsync(string key, string locale, IReadOnlyDictionary<string, object?>? values, CancellationToken cancellationToken)
    {
        var qualified = "SURVEY." + key;
        return await translator.TranslateAsync(qualified, locale, values, cancellationToken).ConfigureAwait(false) ?? qualified;
    }

    private async Task<DetractorRecoveryCase> OpenCoreAsync(SurveyResponse response, SurveyTemplate template, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId.GetValueOrDefault();
        var urgent = SurveyScoring.IsUrgent(response.SurveyType, response.Score);
        var members = await memberships
            .ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null && SupportLeadRoles.Contains(m.Role), cancellationToken)
            .ConfigureAwait(false);
        var account = (await accounts.ListAsync(a => a.ContactId == response.CustomerId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var recovery = new DetractorRecoveryCase
        {
            SurveyResponseId = response.Id,
            CustomerId = response.CustomerId,
            AssignedAccountManagerId = account?.OwnerUserId,
            AssignedSupportLeadId = members.OrderBy(m => m.CreatedAt).FirstOrDefault()?.UserId,
            Priority = urgent ? "urgent" : "high",
            SlaDueAt = clock.UtcNow.AddHours(template.SlaHours > 0 ? template.SlaHours : 24),
        };
        recovery.AssignTenant(tenantId);
        if (account is not null)
        {
            RaiseChurnRisk(account, recovery, urgent ? CrmRiskLevels.Critical : CrmRiskLevels.High);
            accounts.Update(account);
        }

        var locale = SurveyLocales.ForCountry((await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false))?.Country);
        recovery.CrmTaskId = await FollowUpAsync(recovery, account, locale, cancellationToken).ConfigureAwait(false);
        await cases.AddAsync(recovery, cancellationToken).ConfigureAwait(false);
        await NotifyAsync(recovery, response.Score, locale, cancellationToken).ConfigureAwait(false);
        return recovery;
    }

    private async Task<Guid> FollowUpAsync(DetractorRecoveryCase recovery, CrmAccount? account, string locale, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(recovery.CustomerId, cancellationToken).ConfigureAwait(false);
        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["customer"] = contact?.DisplayName ?? string.Empty };
        var subject = await TextAsync("CRM_TASK_SUBJECT", locale, values, cancellationToken).ConfigureAwait(false);
        var task = new CrmActivity
        {
            Subject = subject.Length > 200 ? subject[..200] : subject,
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

    private async Task NotifyAsync(DetractorRecoveryCase recovery, int score, string locale, CancellationToken cancellationToken)
    {
        var recipients = new[] { recovery.AssignedAccountManagerId, recovery.AssignedSupportLeadId }.OfType<Guid>().Distinct().ToList();
        if (recipients.Count == 0)
        {
            return;
        }

        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["score"] = score.ToString(CultureInfo.InvariantCulture) };
        var title = await TextAsync("NOTIFY_TITLE", locale, values, cancellationToken).ConfigureAwait(false);
        var body = await TextAsync("NOTIFY_BODY", locale, values, cancellationToken).ConfigureAwait(false);
        foreach (var userId in recipients)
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
