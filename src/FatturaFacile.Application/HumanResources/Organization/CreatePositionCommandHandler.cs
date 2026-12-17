// <copyright file="CreatePositionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Handles <see cref="CreatePositionCommand"/>.</summary>
/// <param name="positions">The positions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreatePositionCommandHandler(IRepository<Position> positions, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreatePositionCommand, PositionDto>
{
    /// <inheritdoc/>
    public Task<PositionDto> Handle(CreatePositionCommand request, CancellationToken cancellationToken)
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

    private async Task<PositionDto> HandleCoreAsync(CreatePositionCommand request, CancellationToken cancellationToken)
    {
        var position = new Position();
        Apply(position, request);
        var code = position.Code;
        if (await positions.AnyAsync(x => x.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.PositionCodeExists();
        }

        await positions.AddAsync(position, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PositionDto>(position);
    }
}
