// <copyright file="ChildcareDayReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Childcare;

/// <summary>Reads the facts of a child that depend on a day.</summary>
/// <param name="children">The children.</param>
public sealed class ChildcareDayReader(IRepository<ChildcareChild> children)
{
    /// <summary>Returns whether the child is enrolled on the day.</summary>
    /// <param name="child">The child.</param>
    /// <param name="day">The day.</param>
    /// <returns>Whether it is enrolled.</returns>
    public static bool IsEnrolledOn(ChildcareChild child, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(child);
        return child.EnrolledOn <= day && (child.LeftOn is null || child.LeftOn >= day);
    }

    /// <summary>Returns the meals planned on a day by the latest weekly plan that covers it.</summary>
    /// <param name="plans">The weekly plans of one child.</param>
    /// <param name="day">The day.</param>
    /// <returns>The planned meals.</returns>
    public static IReadOnlyList<string> PlannedMeals(IEnumerable<ChildcareWeeklyPlan> plans, DateOnly day)
    {
        var plan = plans
            .Where(p => p.ValidFrom <= day && (p.ValidTo is null || p.ValidTo >= day))
            .OrderByDescending(p => p.ValidFrom)
            .ThenByDescending(p => p.CreatedAt)
            .FirstOrDefault();
        if (plan is null)
        {
            return [];
        }

        var days = JsonSerializer.Deserialize<Dictionary<string, ChildcareWeeklyPlanDay>>(plan.DaysJson, JsonSerializerOptions.Web);
        var weekday = ChildcareVocabulary.Weekdays[((int)day.DayOfWeek + 6) % 7];
        return days is not null && days.TryGetValue(weekday, out var planned) ? planned.Meals ?? [] : [];
    }

    /// <summary>Returns the child a request refers to; an unknown one is a validation error.</summary>
    /// <param name="childId">The child.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Exceptions.RequestValidationException">No such child.</exception>
    public async Task<ChildcareChild> RequireReferencedChildAsync(Guid childId, CancellationToken cancellationToken) =>
        await children.GetByIdAsync(childId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.UnknownReference("child_id");
}
