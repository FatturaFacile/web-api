// <copyright file="StartAcademyMissionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Handles <see cref="StartAcademyMissionCommand"/>.
/// </summary>
/// <param name="learner">The caller.</param>
/// <param name="missions">The missions.</param>
/// <param name="progress">The progress rows.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartAcademyMissionCommandHandler(
    AcademyLearner learner,
    IRepository<InteractiveMission> missions,
    IRepository<UserAcademyProgress> progress,
    IRepository<Tenant> tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<StartAcademyMissionCommand, MissionProgressDto>
{
    /// <inheritdoc/>
    public Task<MissionProgressDto> Handle(StartAcademyMissionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MissionProgressDto> HandleCoreAsync(StartAcademyMissionCommand command, CancellationToken cancellationToken)
    {
        var tenantId = learner.RequireTenantId();
        var userId = learner.RequireUserId();
        var mission = await missions.GetByIdAsync(command.MissionId, cancellationToken).ConfigureAwait(false) ?? throw AcademyErrors.Mission();
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        if (mission.VerificationRuleJson.SandboxOnly && (tenant is null || !AcademySandbox.IsSandbox(tenant)))
        {
            throw AcademyErrors.Sandbox();
        }

        var existing = await progress
            .ListAsync(p => p.TenantId == tenantId && p.UserId == userId && p.MissionId == command.MissionId, cancellationToken)
            .ConfigureAwait(false);
        if (existing.Count > 0)
        {
            return MissionProgressDto.From(existing[0]);
        }

        var row = new UserAcademyProgress(userId, mission.TrackId, mission.Id, clock.UtcNow);
        row.AssignTenant(tenantId);
        await progress.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MissionProgressDto.From(row);
    }
}
