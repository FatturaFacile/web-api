// <copyright file="AllocateAssetToProjectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Allocations;

/// <summary>
/// Handles <see cref="AllocateAssetToProjectCommand"/> (Laravel "ProjectAssetIntegrationService::allocateAssetToProject"): the cost
/// attributed to the project is the hours times the hourly rate plus the days times the daily rate, and the asset takes the project. The
/// allocation events and the audit entry of Laravel are not ported.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="user">The acting user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AllocateAssetToProjectCommandHandler(IRepository<ManagedAsset> assets, IRepository<ProjectAssetAllocation> allocations, ICurrentUserService user, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<AllocateAssetToProjectCommand, ProjectAssetAllocationDto>
{
    /// <inheritdoc/>
    public Task<ProjectAssetAllocationDto> Handle(AllocateAssetToProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectAssetAllocationDto> HandleCoreAsync(AllocateAssetToProjectCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        var hourly = AssetFormat.Round2(request.HourlyRate.Value ?? 0m);
        var daily = AssetFormat.Round2(request.DailyRate.Value ?? 0m);
        var hours = AssetFormat.Round2(request.UtilizedHours.Value ?? 0m);
        var days = AssetFormat.Round2(request.UtilizedDays.Value ?? 0m);
        var projectId = request.ProjectId.Value!.Value;
        var allocation = new ProjectAssetAllocation
        {
            AssetId = asset.Id,
            ProjectId = projectId,
            AllocatedFrom = request.AllocatedFrom.Value ?? DateOnly.FromDateTime(clock.UtcNow),
            AllocatedTo = request.AllocatedTo.Value,
            HourlyRate = hourly,
            DailyRate = daily,
            UtilizedHours = hours,
            UtilizedDays = days,
            AttributedCost = AssetFormat.Round2((hours * hourly) + (days * daily)),
            Status = "active",
            AllocatedByUserId = user.UserId,
            Notes = request.Notes.Value,
        };
        await allocations.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
        asset.ProjectId = projectId;
        assets.Update(asset);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProjectAssetAllocationDto>(allocation);
    }
}
