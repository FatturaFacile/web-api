// <copyright file="EvaluateCrmAccountHealthCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Handles <see cref="EvaluateCrmAccountHealthCommand"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="activities">The activities.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EvaluateCrmAccountHealthCommandHandler(
    IRepository<CrmAccount> accounts,
    IRepository<CrmActivity> activities,
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmAccountHealthProfile> profiles,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<EvaluateCrmAccountHealthCommand, CrmAccountHealthDto>
{
    /// <inheritdoc/>
    public Task<CrmAccountHealthDto> Handle(EvaluateCrmAccountHealthCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal RevenueScore(decimal won) => won switch
    {
        >= 100_000m => 100m,
        >= 30_000m => 80m,
        > 0m => 60m,
        _ => 40m,
    };

    private static decimal InactivityRisk(decimal days) => days switch
    {
        > 90m => 40m,
        > 45m => 20m,
        _ => 0m,
    };

    private static string RiskLevel(decimal health, decimal risk)
    {
        return health switch
        {
            _ when health < 40m || risk >= 75m => CrmRiskLevels.Critical,
            _ when health < 60m || risk >= 50m => CrmRiskLevels.High,
            _ when health < 80m || risk >= 30m => CrmRiskLevels.Medium,
            _ => CrmRiskLevels.Low,
        };
    }

    private async Task<CrmAccountHealthDto> HandleCoreAsync(EvaluateCrmAccountHealthCommand request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmAccount), request.Id);
        var now = clock.UtcNow;
        var since = now.AddDays(-30);
        var id = account.Id;
        var completed = await activities.CountAsync(a => a.RelatedType == CrmRelatedTypes.Account && a.RelatedId == id && a.Status == CrmActivityStatuses.Completed, cancellationToken).ConfigureAwait(false);
        var recent = await activities.CountAsync(a => a.RelatedType == CrmRelatedTypes.Account && a.RelatedId == id && a.CreatedAt >= since, cancellationToken).ConfigureAwait(false);
        var won = (await opportunities.ListAsync(o => o.AccountId == id && o.Status == CrmOpportunityStatuses.Won, cancellationToken).ConfigureAwait(false)).Sum(o => o.Amount);
        var days = account.LastActivityAt is { } last ? (decimal)Math.Floor((now - last).TotalDays) : 90m;

        var activityScore = Math.Clamp(completed * 15m, 10m, 100m);
        var engagementScore = Math.Clamp(recent * 25m, 15m, 100m);
        var revenueScore = RevenueScore(won);
        var riskScore = Math.Min(100m, 10m + InactivityRisk(days));
        var healthIndex = Math.Round((activityScore * 0.25m) + (engagementScore * 0.25m) + (revenueScore * 0.30m) + ((100m - riskScore) * 0.20m), 2, MidpointRounding.AwayFromZero);
        var metrics = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["evaluated_at"] = now,
            ["completed_activities"] = completed,
            ["days_since_interaction"] = days,
        };

        var profile = (await profiles.ListAsync(p => p.AccountId == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (profile is null)
        {
            profile = new CrmAccountHealthProfile { AccountId = id };
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        profile.ActivityScore = activityScore;
        profile.EngagementScore = engagementScore;
        profile.RevenueScore = revenueScore;
        profile.RiskScore = riskScore;
        profile.HealthIndex = healthIndex;
        profile.ChurnRiskIndicator = RiskLevel(healthIndex, riskScore);
        profile.LastInteractionAt = account.LastActivityAt;
        profile.EvaluationMetrics = JsonSerializer.Serialize(metrics);
        account.CustomerHealthIndex = healthIndex;
        account.ChurnRisk = profile.ChurnRiskIndicator;
        accounts.Update(account);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CrmAccountHealthDto
        {
            Id = profile.Id,
            AccountId = id,
            ActivityScore = activityScore,
            EngagementScore = engagementScore,
            RevenueScore = revenueScore,
            RiskScore = riskScore,
            ChurnRiskIndicator = profile.ChurnRiskIndicator,
            HealthIndex = healthIndex,
            LastInteractionAt = profile.LastInteractionAt,
            EvaluationMetrics = metrics,
            UpdatedAt = profile.UpdatedAt,
        };
    }
}
