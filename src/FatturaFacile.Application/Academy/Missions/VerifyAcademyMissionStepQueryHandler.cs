// <copyright file="VerifyAcademyMissionStepQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Handles <see cref="VerifyAcademyMissionStepQuery"/>.
/// </summary>
/// <param name="learner">The caller.</param>
/// <param name="missions">The missions.</param>
/// <param name="progress">The progress rows.</param>
public sealed class VerifyAcademyMissionStepQueryHandler(
    AcademyLearner learner,
    IRepository<InteractiveMission> missions,
    IRepository<UserAcademyProgress> progress)
    : IRequestHandler<VerifyAcademyMissionStepQuery, MissionProgressDto>
{
    /// <inheritdoc/>
    public Task<MissionProgressDto> Handle(VerifyAcademyMissionStepQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MissionProgressDto> HandleCoreAsync(VerifyAcademyMissionStepQuery query, CancellationToken cancellationToken)
    {
        var tenantId = learner.RequireTenantId();
        var userId = learner.RequireUserId();
        _ = await missions.GetByIdAsync(query.MissionId, cancellationToken).ConfigureAwait(false) ?? throw AcademyErrors.Mission();
        var rows = await progress
            .ListAsync(p => p.TenantId == tenantId && p.UserId == userId && p.MissionId == query.MissionId, cancellationToken)
            .ConfigureAwait(false);
        return rows.Count > 0 ? MissionProgressDto.From(rows[0]) : throw AcademyErrors.NotStarted();
    }
}
