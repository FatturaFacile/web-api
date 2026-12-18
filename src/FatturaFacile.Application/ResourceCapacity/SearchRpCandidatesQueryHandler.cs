// <copyright file="SearchRpCandidatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>
/// Handles <see cref="SearchRpCandidatesQuery"/>. An employee is eligible when every required skill is held at the minimum
/// proficiency and is valid through the window, the certificates of the skills that need one are valid, and the net residual
/// availability (net hours minus what is already booked, tentative bookings included) covers the hours per day. The score is
/// 60 % skill proficiency and 40 % availability.
/// </summary>
/// <param name="directory">The resource directory.</param>
/// <param name="skills">The skill compliance.</param>
/// <param name="loader">The capacity loader.</param>
/// <param name="reader">The allocation reader.</param>
public sealed class SearchRpCandidatesQueryHandler(
    RpResourceDirectory directory,
    RpSkillCompliance skills,
    RpCapacityLoader loader,
    RpAllocationReader reader) : IRequestHandler<SearchRpCandidatesQuery, IReadOnlyList<RpCandidateDto>>
{
    private const decimal Epsilon = 0.005m;

    /// <inheritdoc/>
    public Task<IReadOnlyList<RpCandidateDto>> Handle(SearchRpCandidatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RpCandidateDto>> HandleCoreAsync(SearchRpCandidatesQuery request, CancellationToken cancellationToken)
    {
        var start = request.StartDate.Or(fallback: null)!.Value;
        var end = request.EndDate.Or(fallback: null)!.Value;
        var hoursPerDay = request.AllocatedHoursPerDay.Or(fallback: null)!.Value;
        var requirements = (request.Requirements.Or(fallback: null) ?? [])
            .Select(r => new RpRequirement(r.SkillId.Or(fallback: null)!.Value, r.MinLevel.Or(fallback: null)!.Value))
            .ToList();
        var includeIneligible = request.IncludeIneligible.Or(fallback: null) ?? false;
        var limit = request.Limit.Or(fallback: null) ?? 10;

        var resources = await directory.ResourcesAsync(request.DepartmentId.Or(fallback: null), start, cancellationToken).ConfigureAwait(false);
        if (resources.Count == 0)
        {
            return [];
        }

        var ids = resources.Select(r => r.EmployeeId).ToList();
        var assessments = await skills
            .AssessAsync(ids, requirements, end, request.RequireValidCertificates.Or(fallback: null) ?? true, cancellationToken)
            .ConfigureAwait(false);
        var bookings = await reader.BookingsAsync(ids, start, end, cancellationToken).ConfigureAwait(false);
        var daily = await loader.GridAsync(resources, bookings, start, end, weekly: false, cancellationToken).ConfigureAwait(false);
        var extras = resources.Select(r => new RpPlannedBooking(r.EmployeeId, start, end, hoursPerDay, Committed: false, Billable: true));
        var weekly = await loader.GridAsync(resources, [.. bookings, .. extras], start, end, weekly: true, cancellationToken).ConfigureAwait(false);

        var candidates = new List<RpCandidateDto>();
        foreach (var resource in resources)
        {
            var assessment = assessments.GetValueOrDefault(resource.EmployeeId) ?? new RpSkillAssessment([], [], 0m);
            var available = 0m;
            var workable = 0;
            foreach (var cell in (daily.GetValueOrDefault(resource.EmployeeId) ?? new Dictionary<DateOnly, RpLoadCell>()).Values)
            {
                if (cell.NetHours > 0m)
                {
                    workable++;
                    available += Math.Max(0m, cell.NetHours - cell.BookedHours);
                }
            }

            var perDay = workable == 0 ? 0m : available / workable;
            var requested = workable * hoursPerDay;
            var blockers = assessment.Blockers.ToList();
            if (perDay + Epsilon < hoursPerDay)
            {
                blockers.Add(new RpBlockerDto(
                    "insufficient_availability",
                    SkillId: null,
                    new Dictionary<string, object?>(StringComparer.Ordinal)
                    {
                        ["available_hours"] = RpSaturation.Round(available),
                        ["requested_hours"] = RpSaturation.Round(requested),
                    }));
            }

            var eligible = blockers.Count == 0;
            if (!eligible && !includeIneligible)
            {
                continue;
            }

            var skillScore = requirements.Count == 0 ? 1m : assessment.LevelRatio;
            var availability = Math.Min(1m, perDay / hoursPerDay);
            var peak = (weekly.GetValueOrDefault(resource.EmployeeId) ?? new Dictionary<DateOnly, RpLoadCell>()).Values.Select(c => c.LoadPercent).DefaultIfEmpty(0m).Max();
            candidates.Add(new RpCandidateDto
            {
                EmployeeId = resource.EmployeeId,
                EmployeeName = resource.FullName,
                DepartmentName = resource.DepartmentName,
                Score = (int)Math.Round((60m * skillScore) + (40m * availability), 0, MidpointRounding.AwayFromZero),
                Eligible = eligible,
                MatchedSkills = assessment.Matched,
                Blockers = blockers,
                AvailableHours = RpSaturation.Round(available),
                RequestedHours = RpSaturation.Round(requested),
                ResidualHoursPerDay = RpSaturation.Round(perDay),
                PeakLoadAfterPercent = peak,
                HourlyCost = RpSaturation.Round(resource.HourlyCost),
            });
        }

        return
        [
            .. candidates
                .OrderByDescending(c => c.Eligible)
                .ThenByDescending(c => c.Score)
                .ThenByDescending(c => c.AvailableHours)
                .ThenBy(c => c.EmployeeName, StringComparer.Ordinal)
                .Take(Math.Max(1, limit)),
        ];
    }
}
