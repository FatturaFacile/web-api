// <copyright file="UpdatePositionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Handles <see cref="UpdatePositionCommand"/>.</summary>
/// <param name="positions">The positions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdatePositionCommandHandler(IRepository<Position> positions, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<UpdatePositionCommand, PositionDto>
{
    /// <inheritdoc/>
    public Task<PositionDto> Handle(UpdatePositionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(Position position, PositionFields fields)
    {
        position.Code = fields.Code.Or(fallback: null)?.Trim() ?? position.Code;
        position.Title = fields.Title.Or(fallback: null)?.Trim() ?? position.Title;
        position.DepartmentId = fields.DepartmentId.Or(position.DepartmentId);
        position.JobGradeId = fields.JobGradeId.Or(position.JobGradeId);
        position.ReportsToPositionId = fields.ReportsToPositionId.Or(position.ReportsToPositionId);
        position.HeadcountBudget = fields.HeadcountBudget.Or(fallback: null) ?? position.HeadcountBudget;
        position.IsCriticalRole = fields.IsCriticalRole.Or(fallback: null) ?? position.IsCriticalRole;
        position.IsActive = fields.IsActive.Or(fallback: null) ?? position.IsActive;
    }

    private async Task<PositionDto> HandleCoreAsync(UpdatePositionCommand request, CancellationToken cancellationToken)
    {
        var position = await positions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.PositionNotFound();
        Apply(position, request);
        if (position.ReportsToPositionId == position.Id)
        {
            throw HrErrors.PositionSelfReporting();
        }

        var code = position.Code;
        if (await positions.AnyAsync(x => x.Code == code && x.Id != request.Id, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.PositionCodeExists();
        }

        positions.Update(position);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PositionDto>(position);
    }
}
