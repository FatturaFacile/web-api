// <copyright file="DetractorRecovery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Opens the recovery case of a detractor: the SLA, the account manager and the support lead, and the churn risk of the account;
/// the follow-up task and the alerts are added with it. Nothing is saved here: the caller saves everything with the answer.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="accounts">The CRM accounts.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The companies.</param>
/// <param name="followUp">The follow-up task and the alerts.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="clock">The clock.</param>
public sealed class DetractorRecovery(
    IRepository<DetractorRecoveryCase> cases,
    IRepository<CrmAccount> accounts,
    IRepository<TenantMembership> memberships,
    IRepository<Tenant> tenants,
    DetractorFollowUp followUp,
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

        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var locale = SurveyLocales.ForCountry(tenant?.Country);
        recovery.CrmTaskId = await followUp.AddTaskAsync(recovery, account, locale, cancellationToken).ConfigureAwait(false);
        await cases.AddAsync(recovery, cancellationToken).ConfigureAwait(false);
        await followUp.NotifyAsync(recovery, response.Score, locale, cancellationToken).ConfigureAwait(false);
        return recovery;
    }
}
