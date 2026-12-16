// <copyright file="AssignAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Assignments;

/// <summary>
/// Handles <see cref="AssignAssetCommand"/> (Laravel "AssetLifecycleService::assignAsset"): the active assignment of the asset is returned
/// and a new one is opened. The assigned event of Laravel is not ported.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="user">The acting user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AssignAssetCommandHandler(IRepository<ManagedAsset> assets, IRepository<AssetAssignment> assignments, ICurrentUserService user, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<AssignAssetCommand, AssetAssignmentDto>
{
    /// <inheritdoc/>
    public Task<AssetAssignmentDto> Handle(AssignAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetAssignmentDto> HandleCoreAsync(AssignAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        AssetGuards.EnsureOpen(asset);
        var now = clock.UtcNow;
        var today = DateOnly.FromDateTime(now);
        foreach (var active in await assignments.ListAsync(a => a.AssetId == asset.Id && a.Status == "active", cancellationToken).ConfigureAwait(false))
        {
            active.Status = "returned";
            active.ReturnedAt = today;
            assignments.Update(active);
        }

        var assignment = new AssetAssignment
        {
            AssetId = asset.Id,
            AssignmentNumber = AssetNumbering.Dated("ASN", now),
            AssigneeType = request.AssigneeType.Value ?? "employee",
            AssigneeId = request.AssigneeId.Value,
            AssigneeName = request.AssigneeName.Value!,
            DepartmentId = request.DepartmentId.Value,
            ProjectId = request.ProjectId.Value,
            LocationId = request.LocationId.Value ?? asset.LocationId,
            AssignedAt = request.AssignedAt.Value ?? today,
            ExpectedReturnAt = request.ExpectedReturnAt.Value,
            ConditionOnAssignment = asset.Condition,
            Status = "active",
            AssignedBy = user.UserId,
            Notes = request.Notes.Value,
        };
        await assignments.AddAsync(assignment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetAssignmentDto>(assignment);
    }
}
