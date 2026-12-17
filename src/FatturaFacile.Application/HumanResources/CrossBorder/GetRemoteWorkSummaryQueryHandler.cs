// <copyright file="GetRemoteWorkSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Handles <see cref="GetRemoteWorkSummaryQuery"/>.</summary>
/// <param name="logs">The logs dependency.</param>
/// <param name="profiles">The profiles dependency.</param>
/// <param name="access">The access dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class GetRemoteWorkSummaryQueryHandler(IRepository<RemoteWorkLog> logs, IRepository<WorkPermitProfile> profiles, DossierAccess access, IMapper mapper) : IRequestHandler<GetRemoteWorkSummaryQuery, RemoteWorkSummaryDto>
{
    /// <inheritdoc/>
    public Task<RemoteWorkSummaryDto> Handle(GetRemoteWorkSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RemoteWorkSummaryDto> HandleCoreAsync(GetRemoteWorkSummaryQuery request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = employee.Id;
        var found = await profiles.ListAsync(x => x.EmployeeId == id, cancellationToken).ConfigureAwait(false);
        var profile = found.Count == 0 ? new WorkPermitProfile() : found[0];
        var latest = logs.Query().Where(x => x.EmployeeId == id).OrderByDescending(x => x.WorkDate).Take(50).ToList();
        return new RemoteWorkSummaryDto
        {
            DaysUsedYtd = profile.RemoteWorkDaysUsedYtd,
            AnnualBaseline = profile.AnnualWorkingDaysBaseline,
            CapPercent = profile.RemoteWorkDaysCapPercent,
            PercentageYtd = TeleworkRules.Percentage(profile),
            AlertLevel = TeleworkRules.AlertLevel(profile),
            Logs = [.. latest.Select(mapper.Map<RemoteWorkLogDto>)],
        };
    }
}
