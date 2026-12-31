// <copyright file="GetChildcareRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Builds the monthly register.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="children">The children.</param>
/// <param name="groups">The groups.</param>
/// <param name="attendances">The attendances.</param>
/// <param name="protector">The field protection.</param>
public sealed class GetChildcareRegisterQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareGroup> groups,
    IRepository<ChildcareAttendance> attendances,
    ISecretProtector protector)
    : IRequestHandler<GetChildcareRegisterQuery, ChildcareRegisterDto>
{
    /// <inheritdoc/>
    public Task<ChildcareRegisterDto> Handle(GetChildcareRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareRegisterDto> HandleCoreAsync(GetChildcareRegisterQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        if (request.GroupId is { } group && !await groups.AnyAsync(g => g.Id == group, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.UnknownReference("group_id");
        }

        _ = ChildcareClock.TryParseMonth(request.Month, out var start);
        var end = start.AddMonths(1).AddDays(-1);
        var groupId = request.GroupId;
        var found = await children
            .ListAsync(c => c.EnrolledOn <= end && (c.LeftOn == null || c.LeftOn >= start), cancellationToken)
            .ConfigureAwait(false);
        var listed = found.Where(c => groupId is null || c.GroupId == groupId).ToList();
        var ids = listed.ConvertAll(c => c.Id);
        var recorded = await attendances
            .ListAsync(a => ids.Contains(a.ChildId) && a.Date >= start && a.Date <= end, cancellationToken)
            .ConfigureAwait(false);
        var byChild = recorded.ToLookup(a => a.ChildId);
        var rows = listed
            .Select(c => Row(c, byChild[c.Id]))
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.ReferenceCode, StringComparer.Ordinal)
            .ToList();
        return new ChildcareRegisterDto(request.Month!, rows);
    }

    private ChildcareRegisterChildDto Row(ChildcareChild child, IEnumerable<ChildcareAttendance> records)
    {
        var days = new SortedDictionary<string, ChildcareRegisterDayDto>(StringComparer.Ordinal);
        var present = 0;
        foreach (var record in records)
        {
            days[record.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)] = new ChildcareRegisterDayDto(
                record.Status,
                record.AbsenceReason,
                ChildcareClock.TimeOfDay(record.CheckInAt),
                ChildcareClock.TimeOfDay(record.CheckOutAt));
            present += string.Equals(record.Status, ChildcareAttendanceStatuses.Present, StringComparison.Ordinal) ? 1 : 0;
        }

        var name = $"{protector.Unprotect(child.LastNameProtected)} {protector.Unprotect(child.FirstNameProtected)}";
        return new ChildcareRegisterChildDto(child.Id, child.ReferenceCode, name, present, days);
    }
}
