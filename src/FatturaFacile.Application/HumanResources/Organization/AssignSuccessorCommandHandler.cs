// <copyright file="AssignSuccessorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Handles <see cref="AssignSuccessorCommand"/>.</summary>
/// <param name="positions">The positions.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AssignSuccessorCommandHandler(IRepository<Position> positions, HrAudit audit, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<AssignSuccessorCommand, PositionDto>
{
    /// <inheritdoc/>
    public Task<PositionDto> Handle(AssignSuccessorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PositionDto> HandleCoreAsync(AssignSuccessorCommand request, CancellationToken cancellationToken)
    {
        var position = await positions.GetByIdAsync(request.PositionId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.PositionNotFound();
        position.SuccessorEmployeeId = request.SuccessorEmployeeId.Value;
        position.ReadinessLevel = request.ReadinessLevel.Or(fallback: null) ?? "ready_1_2_years";
        positions.Update(position);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["successor_employee_id"] = position.SuccessorEmployeeId, ["readiness_level"] = position.ReadinessLevel };
        await audit.AppendAsync("HR_SUCCESSOR_ASSIGNED", nameof(Position), position.Id, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PositionDto>(position);
    }
}
