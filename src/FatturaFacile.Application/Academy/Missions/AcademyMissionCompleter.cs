// <copyright file="AcademyMissionCompleter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Completes the started missions of a sandbox tenant whose rule matches an ERP event, awarding experience points and
/// badges and issuing the certificate with the last mission of a track (Laravel "EvaluateMissionCompletionEventCommand").
/// Events of other tenants are ignored: production activity never advances the Academy.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="missions">The missions.</param>
/// <param name="progress">The progress rows.</param>
/// <param name="issuer">The certificate issuance.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcademyMissionCompleter(
    IRepository<Tenant> tenants,
    IRepository<InteractiveMission> missions,
    IRepository<UserAcademyProgress> progress,
    AcademyCertificateIssuer issuer,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Evaluates an event.</summary>
    /// <param name="notification">The event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of missions completed.</returns>
    public Task<int> CompleteAsync(AcademyErpEventNotification notification, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notification);
        return CompleteCoreAsync(notification, cancellationToken);
    }

    private async Task<int> CompleteCoreAsync(AcademyErpEventNotification notification, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(notification.TenantId, cancellationToken).ConfigureAwait(false);
        if (tenant is null || !AcademySandbox.IsSandbox(tenant))
        {
            return 0;
        }

        var previous = tenantProvider.TenantId;
        tenantProvider.SetTenant(tenant.Id);
        try
        {
            return await CompletePendingAsync(tenant.Id, notification, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            tenantProvider.SetTenant(previous);
        }
    }

    private async Task<int> CompletePendingAsync(Guid tenantId, AcademyErpEventNotification notification, CancellationToken cancellationToken)
    {
        var pending = await progress
            .ListAsync(p => p.TenantId == tenantId && p.Status == AcademyProgressStatuses.Started, cancellationToken)
            .ConfigureAwait(false);
        var completed = 0;
        foreach (var row in pending.OrderBy(p => p.Id))
        {
            var mission = await missions.GetByIdAsync(row.MissionId, cancellationToken).ConfigureAwait(false);
            if (mission is null || !VerificationRuleEvaluator.Matches(mission.VerificationRuleJson, notification.EventName, notification.Payload))
            {
                continue;
            }

            row.Complete(mission.XpReward, mission.BadgeCode, clock.UtcNow);
            progress.Update(row);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await issuer.IssueWhenTrackIsCompleteAsync(tenantId, row, cancellationToken).ConfigureAwait(false);
            completed++;
        }

        return completed;
    }
}
