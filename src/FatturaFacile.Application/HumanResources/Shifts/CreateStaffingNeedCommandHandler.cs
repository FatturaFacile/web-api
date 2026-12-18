// <copyright file="CreateStaffingNeedCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="CreateStaffingNeedCommand"/>.</summary>
/// <param name="needs">The staffing needs.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateStaffingNeedCommandHandler(IRepository<StaffingNeed> needs, IUnitOfWork unitOfWork) : IRequestHandler<CreateStaffingNeedCommand, StaffingNeedDto>
{
    /// <inheritdoc/>
    public Task<StaffingNeedDto> Handle(CreateStaffingNeedCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StaffingNeedDto> HandleCoreAsync(CreateStaffingNeedCommand request, CancellationToken cancellationToken)
    {
        var need = new StaffingNeed
        {
            DepartmentId = request.DepartmentId.Value!.Value,
            ShiftTypeId = request.ShiftTypeId.Value!.Value,
            DayKind = request.DayKind.Value!,
            RequiredCount = request.RequiredCount.Value!.Value,
            ValidFrom = request.ValidFrom.Value!.Value,
            ValidTo = request.ValidTo.Or(fallback: null),
        };
        await needs.AddAsync(need, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ShiftViews.NeedOf(need);
    }
}
