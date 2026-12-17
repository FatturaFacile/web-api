// <copyright file="AddRemoteWorkLogCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Handles <see cref="AddRemoteWorkLogCommand"/>.</summary>
/// <param name="logs">The logs dependency.</param>
/// <param name="profiles">The profiles dependency.</param>
/// <param name="access">The access dependency.</param>
/// <param name="recorder">The recorder dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class AddRemoteWorkLogCommandHandler(IRepository<RemoteWorkLog> logs, IRepository<WorkPermitProfile> profiles, DossierAccess access, DossierRecorder recorder, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<AddRemoteWorkLogCommand, RemoteWorkLogDto>
{
    /// <inheritdoc/>
    public Task<RemoteWorkLogDto> Handle(AddRemoteWorkLogCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RemoteWorkLogDto> HandleCoreAsync(AddRemoteWorkLogCommand request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var id = employee.Id;
        var day = request.WorkDate.Or(fallback: null) ?? access.Today;
        var fraction = request.DayFraction.Or(fallback: null) ?? 1m;
        var sameDay = await logs.ListAsync(x => x.EmployeeId == id && x.WorkDate == day, cancellationToken).ConfigureAwait(false);
        if (sameDay.Sum(x => x.DayFraction) + fraction > 1m)
        {
            throw new FieldRuleViolationException("hr_remote_work_day_exceeded", "day_fraction", "More than one day is already recorded on this date.");
        }

        var log = new RemoteWorkLog
        {
            EmployeeId = id,
            WorkDate = day,
            DayFraction = fraction,
            Source = request.Source.Or(fallback: null) ?? "manual",
            Notes = request.Notes.Or(fallback: null),
        };
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        if (day.Year == access.Today.Year)
        {
            foreach (var profile in await profiles.ListAsync(x => x.EmployeeId == id, cancellationToken).ConfigureAwait(false))
            {
                profile.RemoteWorkDaysUsedYtd += fraction;
                profiles.Update(profile);
            }
        }

        await recorder.AppendAsync("HR_REMOTE_WORK_LOGGED", nameof(RemoteWorkLog), log.Id, id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RemoteWorkLogDto>(log);
    }
}
