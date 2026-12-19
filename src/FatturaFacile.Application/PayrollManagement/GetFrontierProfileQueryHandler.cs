// <copyright file="GetFrontierProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetFrontierProfileQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="clock">The clock.</param>
public sealed class GetFrontierProfileQueryHandler(PayrollEmployees employees, FrontierProfiles frontier, IDateTimeProvider clock)
    : IRequestHandler<GetFrontierProfileQuery, FrontierProfileDto>
{
    /// <inheritdoc/>
    public Task<FrontierProfileDto> Handle(GetFrontierProfileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierProfileDto> HandleCoreAsync(GetFrontierProfileQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var year = request.Filter.Year ?? clock.UtcNow.Year;
        var (profile, classification) = await frontier.ClassifyEmployeeAsync(employee.Id, year, frontier.RulesOf(year), cancellationToken).ConfigureAwait(false);
        var municipality = await frontier.MunicipalityAsync(profile.FrontierMunicipalityIstat, cancellationToken).ConfigureAwait(false);
        return FrontierProfiles.Present(employee, profile, municipality, classification);
    }
}
