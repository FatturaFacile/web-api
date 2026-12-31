// <copyright file="ChildcareDailyReportBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Childcare;

/// <summary>Builds the day of a child as the family sees it: internal notes are left out.</summary>
/// <param name="attendances">The attendances.</param>
/// <param name="persons">The reference persons.</param>
/// <param name="plans">The weekly plans.</param>
/// <param name="notes">The notes.</param>
/// <param name="protector">The field protection.</param>
public sealed class ChildcareDailyReportBuilder(
    IRepository<ChildcareAttendance> attendances,
    IRepository<ChildcareReferencePerson> persons,
    IRepository<ChildcareWeeklyPlan> plans,
    IRepository<ChildcareNote> notes,
    ISecretProtector protector)
{
    /// <summary>Builds the report of a child the caller may see.</summary>
    /// <param name="childId">The child.</param>
    /// <param name="day">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<ChildcareDailyReportDto> BuildAsync(Guid childId, DateOnly day, CancellationToken cancellationToken)
    {
        var found = await attendances.ListAsync(a => a.ChildId == childId && a.Date == day, cancellationToken).ConfigureAwait(false);
        var attendance = found.Count > 0 ? found[0] : null;
        var person = attendance?.PickedUpBy is { } personId
            ? await persons.GetByIdAsync(personId, cancellationToken).ConfigureAwait(false)
            : null;
        var planned = await plans.ListAsync(p => p.ChildId == childId, cancellationToken).ConfigureAwait(false);
        var written = await notes.ListAsync(n => n.ChildId == childId && n.Date == day && n.VisibleToFamily, cancellationToken).ConfigureAwait(false);
        return new ChildcareDailyReportDto(
            childId,
            day,
            attendance?.Status,
            ChildcareClock.TimeOfDay(attendance?.CheckInAt),
            ChildcareClock.TimeOfDay(attendance?.CheckOutAt),
            person is null ? null : protector.Unprotect(person.FullNameProtected),
            ChildcareDayReader.PlannedMeals(planned, day),
            [.. written.OrderBy(n => n.CreatedAt).ThenBy(n => n.Id).Select(n => new ChildcareDailyReportNoteDto(n.Category, protector.Unprotect(n.BodyProtected)))]);
    }
}
