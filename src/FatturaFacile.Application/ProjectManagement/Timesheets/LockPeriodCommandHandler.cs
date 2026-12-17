// <copyright file="LockPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="LockPeriodCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="sheets">The sheets.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class LockPeriodCommandHandler(PrjAccess access, WeeklyTimesheets sheets, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<LockPeriodCommand, TimesheetPeriodDto>
{
    /// <inheritdoc/>
    public Task<TimesheetPeriodDto> Handle(LockPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimesheetPeriodDto> HandleCoreAsync(LockPeriodCommand request, CancellationToken cancellationToken)
    {

        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var period = await sheets.RequireAsync(request.PeriodId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(period.Status, PrjTimesheetVocabulary.Approved, StringComparison.Ordinal))
        {
            throw TimesheetErrors.LockOnlyApproved(period.Status);
        }

        period.Status = PrjTimesheetVocabulary.Locked;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimesheetPeriodDto>(period);
    }
}
