// <copyright file="SaveFrontierProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SaveFrontierProfileCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="clock">The clock.</param>
public sealed class SaveFrontierProfileCommandHandler(PayrollEmployees employees, FrontierProfiles frontier, IRepository<PayrollEmployeeProfile> profiles, IDateTimeProvider clock)
    : IRequestHandler<SaveFrontierProfileCommand, FrontierProfileDto>
{
    /// <inheritdoc/>
    public Task<FrontierProfileDto> Handle(SaveFrontierProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(PayrollEmployeeProfile profile, SaveFrontierProfileCommand request)
    {
        if (request.Regime.HasValue)
        {
            profile.FrontierRegime = request.Regime.Value;
        }

        if (request.StatusValidFrom.HasValue)
        {
            profile.FrontierStatusValidFrom = request.StatusValidFrom.Value;
        }

        if (request.ContinuousEmploymentSince.HasValue)
        {
            profile.FrontierContinuousSince = request.ContinuousEmploymentSince.Value;
        }

        if (request.EmploymentInterrupted.HasValue)
        {
            profile.FrontierEmploymentInterrupted = request.EmploymentInterrupted.Value ?? false;
        }

        if (request.ResidenceMunicipalityIstat.HasValue)
        {
            profile.FrontierMunicipalityIstat = request.ResidenceMunicipalityIstat.Value;
        }

        if (request.ReturnsDaily.HasValue)
        {
            profile.FrontierReturnsDaily = request.ReturnsDaily.Value ?? true;
        }

        if (request.WorkCanton.HasValue)
        {
            profile.WorkCanton = request.WorkCanton.Value?.ToUpperInvariant();
        }

        if (request.SwissPermitType.HasValue)
        {
            profile.SwissPermitType = request.SwissPermitType.Value;
        }

        if (request.Apply80PercentBasis.HasValue)
        {
            profile.FrontierApply80PercentBasis = request.Apply80PercentBasis.Value ?? false;
        }
    }

    private async Task<FrontierProfileDto> HandleCoreAsync(SaveFrontierProfileCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var year = request.Year.Value ?? clock.UtcNow.Year;
        var stored = await frontier.FindAsync(employee.Id, cancellationToken).ConfigureAwait(false);
        var profile = stored ?? FrontierProfiles.NewProfile(employee.Id);
        Apply(profile, request);
        if (request.ResidenceMunicipalityIstat.HasValue)
        {
            var place = await frontier.MunicipalityAsync(profile.FrontierMunicipalityIstat, cancellationToken).ConfigureAwait(false);
            profile.FrontierCommuneInZone = place?.InBorderZone;
        }

        if (stored is null)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        var classification = await frontier.ClassifyAsync(profile, year, frontier.RulesOf(year), cancellationToken).ConfigureAwait(false);
        var municipality = await frontier.MunicipalityAsync(profile.FrontierMunicipalityIstat, cancellationToken).ConfigureAwait(false);
        return FrontierProfiles.Present(employee, profile, municipality, classification);
    }
}
