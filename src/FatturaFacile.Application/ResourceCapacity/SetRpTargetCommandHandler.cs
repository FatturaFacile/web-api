// <copyright file="SetRpTargetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="SetRpTargetCommand"/>.</summary>
/// <param name="targets">The targets.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SetRpTargetCommandHandler(
    IRepository<RpUtilizationTarget> targets,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<SetRpTargetCommand, RpTargetDto>
{
    /// <inheritdoc/>
    public Task<RpTargetDto> Handle(SetRpTargetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RpTargetDto> HandleCoreAsync(SetRpTargetCommand request, CancellationToken cancellationToken)
    {
        var departmentId = request.DepartmentId.Or(fallback: null);
        var costCenterId = request.CostCenterId.Or(fallback: null);
        var existing = await targets.ListAsync(t => t.DepartmentId == departmentId && t.CostCenterId == costCenterId, cancellationToken).ConfigureAwait(false);
        var target = existing.Count > 0 ? existing[0] : new RpUtilizationTarget { DepartmentId = departmentId, CostCenterId = costCenterId };
        target.TargetPercent = decimal.Round(request.TargetPercent.Or(fallback: null)!.Value, 2, MidpointRounding.AwayFromZero);
        if (existing.Count > 0)
        {
            targets.Update(target);
        }
        else
        {
            await targets.AddAsync(target, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RpTargetDto>(target);
    }
}
