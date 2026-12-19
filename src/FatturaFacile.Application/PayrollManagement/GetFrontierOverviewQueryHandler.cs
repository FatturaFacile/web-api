// <copyright file="GetFrontierOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetFrontierOverviewQuery"/>.</summary>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="payslips">The payslips.</param>
/// <param name="runs">The runs.</param>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="employees">The employees.</param>
public sealed class GetFrontierOverviewQueryHandler(
    IRepository<PayrollEmployeeProfile> profiles,
    IRepository<PayrollPayslip> payslips,
    IRepository<PayrollRunRecord> runs,
    FrontierProfiles frontier,
    PayrollEmployees employees) : IRequestHandler<GetFrontierOverviewQuery, FrontierOverviewDto>
{
    /// <inheritdoc/>
    public Task<FrontierOverviewDto> Handle(GetFrontierOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Year!.Value, cancellationToken);
    }

    private async Task<FrontierOverviewDto> HandleCoreAsync(int year, CancellationToken cancellationToken)
    {
        var rules = frontier.RulesOf(year);
        var italians = await profiles.ListAsync(p => p.ResidenceCountry == "IT", cancellationToken).ConfigureAwait(false);
        var ids = italians.Select(p => p.EmployeeId).ToList();
        var people = await employees.ByIdAsync(ids, cancellationToken).ConfigureAwait(false);
        var nights = await frontier.NightsAsync(year, cancellationToken).ConfigureAwait(false);
        var codes = italians.Select(p => p.FrontierMunicipalityIstat).OfType<string>().Where(code => code.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        var places = await frontier.MunicipalitiesAsync(codes, cancellationToken).ConfigureAwait(false);
        var finalRuns = (await runs.ListAsync(r => r.Year == year && r.Status == PayrollRunStatuses.Final, cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToList();
        var slips = (await payslips.ListAsync(p => p.Year == year && ids.Contains(p.EmployeeId), cancellationToken).ConfigureAwait(false))
            .Where(p => finalRuns.Contains(p.PayrollRunId))
            .ToLookup(p => p.EmployeeId);

        List<FrontierOverviewWorkerDto> workers = [];
        foreach (var profile in italians)
        {
            if (!people.TryGetValue(profile.EmployeeId, out var employee))
            {
                continue;
            }

            var place = profile.FrontierMunicipalityIstat is { Length: > 0 } code && places.TryGetValue(code, out var found) ? found : null;
            var spent = nights.GetValueOrDefault(profile.EmployeeId);
            var classification = FrontierProfiles.Classify(profile, spent, place, rules);
            var own = slips[profile.EmployeeId].ToList();
            workers.Add(new FrontierOverviewWorkerDto
            {
                EmployeeId = employee.Id,
                EmployeeName = employee.FullName,
                Regime = classification.EffectiveRegime,
                SuggestedRegime = classification.SuggestedRegime,
                Issues = classification.Issues,
                NightsAway = spent,
                MaximumNightsAway = rules.MaximumNightsAway,
                PayslipCount = own.Count,
                GrossSalary = FrontierDecimals.Money(own.Sum(p => p.GrossSalary)),
            });
        }

        IReadOnlyList<FrontierOverviewWorkerDto> ordered = [.. workers.OrderBy(w => w.EmployeeName, StringComparer.OrdinalIgnoreCase)];
        return new FrontierOverviewDto { Year = year, Workers = ordered, WorkersWithIssues = ordered.Count(w => w.Issues.Count > 0) };
    }
}
