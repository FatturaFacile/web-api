// <copyright file="UpsertStaffingThresholdCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="UpsertStaffingThresholdCommand"/>.</summary>
/// <param name="thresholds">The staffing thresholds.</param>
/// <param name="departments">The departments.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpsertStaffingThresholdCommandHandler(IRepository<LmStaffingThreshold> thresholds, IRepository<Department> departments, LmActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<UpsertStaffingThresholdCommand, LmStaffingThresholdDto>
{
    /// <inheritdoc/>
    public Task<LmStaffingThresholdDto> Handle(UpsertStaffingThresholdCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmStaffingThresholdDto> HandleCoreAsync(UpsertStaffingThresholdCommand command, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var department = await departments.GetByIdAsync(command.DepartmentId, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.DepartmentNotFound();
        var threshold = (await thresholds.ListAsync(x => x.DepartmentId == command.DepartmentId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var creating = threshold is null;
        threshold ??= new LmStaffingThreshold { DepartmentId = command.DepartmentId };
        threshold.MinPresentCount = command.MinPresentCount!.Value;
        threshold.MinPresentPercent = command.MinPresentPercent!.Value;
        threshold.EnforceHardBlock = command.EnforceHardBlock ?? threshold.EnforceHardBlock;
        threshold.EffectiveFrom = command.EffectiveFrom;
        threshold.EffectiveTo = command.EffectiveTo;
        threshold.Notes = command.Notes;
        threshold.IsActive = command.IsActive ?? threshold.IsActive;
        if (creating)
        {
            await thresholds.AddAsync(threshold, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            thresholds.Update(threshold);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return LmViews.Threshold(threshold, department);
    }
}
