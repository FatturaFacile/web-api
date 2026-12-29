// <copyright file="GetChildcareDailyReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Builds the daily report.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="children">The children.</param>
/// <param name="attendances">The attendances.</param>
/// <param name="persons">The reference persons.</param>
/// <param name="plans">The weekly plans.</param>
/// <param name="notes">The notes.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class GetChildcareDailyReportQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareAttendance> attendances,
    IRepository<ChildcareReferencePerson> persons,
    IRepository<ChildcareWeeklyPlan> plans,
    IRepository<ChildcareNote> notes,
    ISecretProtector protector,
    TimeProvider timeProvider)
    : IRequestHandler<GetChildcareDailyReportQuery, ChildcareDailyReportDto>
{
    /// <inheritdoc/>
    public Task<ChildcareDailyReportDto> Handle(GetChildcareDailyReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareDailyReportDto> HandleCoreAsync(GetChildcareDailyReportQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        if (!await children.AnyAsync(c => c.Id == request.ChildId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.NotFound();
        }

        if (!ChildcareDateRules.TryParse(request.Date, out var day))
        {
            day = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        }

        var found = await attendances.ListAsync(a => a.ChildId == request.ChildId && a.Date == day, cancellationToken).ConfigureAwait(false);
        var attendance = found.Count > 0 ? found[0] : null;
        var person = attendance?.PickedUpBy is { } personId
            ? await persons.GetByIdAsync(personId, cancellationToken).ConfigureAwait(false)
            : null;
        var planned = await plans.ListAsync(p => p.ChildId == request.ChildId, cancellationToken).ConfigureAwait(false);
        var written = await notes.ListAsync(n => n.ChildId == request.ChildId && n.Date == day && n.VisibleToFamily, cancellationToken).ConfigureAwait(false);
        return new ChildcareDailyReportDto(
            request.ChildId,
            day,
            attendance?.Status,
            ChildcareClock.TimeOfDay(attendance?.CheckInAt),
            ChildcareClock.TimeOfDay(attendance?.CheckOutAt),
            person is null ? null : protector.Unprotect(person.FullNameProtected),
            ChildcareDayReader.PlannedMeals(planned, day),
            [.. written.OrderBy(n => n.CreatedAt).ThenBy(n => n.Id).Select(n => new ChildcareDailyReportNoteDto(n.Category, protector.Unprotect(n.BodyProtected)))]);
    }
}
