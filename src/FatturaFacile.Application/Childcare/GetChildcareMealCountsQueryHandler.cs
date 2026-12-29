// <copyright file="GetChildcareMealCountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Counts the meals.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="children">The children.</param>
/// <param name="attendances">The attendances.</param>
/// <param name="plans">The weekly plans.</param>
/// <param name="protector">The field protection.</param>
public sealed class GetChildcareMealCountsQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareAttendance> attendances,
    IRepository<ChildcareWeeklyPlan> plans,
    ISecretProtector protector)
    : IRequestHandler<GetChildcareMealCountsQuery, ChildcareMealCountsDto>
{
    /// <inheritdoc/>
    public Task<ChildcareMealCountsDto> Handle(GetChildcareMealCountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareMealCountsDto> HandleCoreAsync(GetChildcareMealCountsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        _ = ChildcareDateRules.TryParse(request.Date, out var day);
        var expected = await children
            .ListAsync(c => c.Status == ChildcareChildStatuses.Active && c.EnrolledOn <= day && (c.LeftOn == null || c.LeftOn >= day), cancellationToken)
            .ConfigureAwait(false);
        var ids = expected.Select(c => c.Id).ToList();
        var planned = (await plans.ListAsync(p => ids.Contains(p.ChildId), cancellationToken).ConfigureAwait(false)).ToLookup(p => p.ChildId);
        var absent = (await attendances.ListAsync(a => a.Date == day && a.Status == ChildcareAttendanceStatuses.Absent, cancellationToken).ConfigureAwait(false))
            .Select(a => a.ChildId)
            .ToHashSet();
        var counts = ChildcareVocabulary.Meals.ToDictionary(meal => meal, _ => 0, StringComparer.Ordinal);
        List<ChildcareDietaryRequirementDto> requirements = [];
        foreach (var child in expected.Where(c => !absent.Contains(c.Id)).OrderBy(c => c.ReferenceCode, StringComparer.Ordinal))
        {
            var meals = ChildcareDayReader.PlannedMeals(planned[child.Id], day);
            if (meals.Count == 0)
            {
                continue;
            }

            foreach (var meal in meals)
            {
                counts[meal] = counts.GetValueOrDefault(meal) + 1;
            }

            if (child.AllergiesProtected is not null || child.DietaryNotesProtected is not null)
            {
                requirements.Add(Requirement(child));
            }
        }

        return new ChildcareMealCountsDto(day, counts, requirements);
    }

    private ChildcareDietaryRequirementDto Requirement(ChildcareChild child) =>
        new(
            child.ReferenceCode,
            $"{protector.Unprotect(child.FirstNameProtected)} {protector.Unprotect(child.LastNameProtected)}",
            Open(child.AllergiesProtected),
            Open(child.DietaryNotesProtected));

    private string? Open(string? value) => value is null ? null : protector.Unprotect(value);
}
