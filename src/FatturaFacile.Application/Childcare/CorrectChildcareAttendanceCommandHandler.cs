// <copyright file="CorrectChildcareAttendanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Corrects an attendance and keeps every previous value.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="attendances">The attendances.</param>
/// <param name="corrections">The corrections.</param>
/// <param name="presenter">The attendance presenter.</param>
/// <param name="protector">The field protection.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CorrectChildcareAttendanceCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareAttendance> attendances,
    IRepository<ChildcareAttendanceCorrection> corrections,
    ChildcareAttendancePresenter presenter,
    ISecretProtector protector,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CorrectChildcareAttendanceCommand, ChildcareAttendanceDto>
{
    /// <inheritdoc/>
    public Task<ChildcareAttendanceDto> Handle(CorrectChildcareAttendanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Text(DateTime? instant) =>
        instant is { } value ? DateTime.SpecifyKind(value, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssK", CultureInfo.InvariantCulture) : null;

    private static string? Text(decimal? number) => number?.ToString("0.0", CultureInfo.InvariantCulture);

    private static void Track(List<(string Field, string? Before, string? After)> changes, string field, string? before, string? after)
    {
        if (!string.Equals(before, after, StringComparison.Ordinal))
        {
            changes.Add((field, before, after));
        }
    }

    private async Task<ChildcareAttendanceDto> HandleCoreAsync(CorrectChildcareAttendanceCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var attendance = await attendances.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        var changes = Apply(attendance, request);
        if (attendance.CheckInAt is { } arrival && attendance.CheckOutAt is { } departure && departure < arrival)
        {
            throw ChildcareErrors.RuleViolation("childcare.check_out_before_check_in", "The check-out precedes the check-in.");
        }

        foreach (var (field, before, after) in changes)
        {
            var correction = new ChildcareAttendanceCorrection
            {
                AttendanceId = attendance.Id,
                Field = field,
                OldValueProtected = before is null ? null : protector.Protect(before),
                NewValueProtected = after is null ? null : protector.Protect(after),
                Reason = request.Reason!.Trim(),
                CorrectedBy = currentUser.UserId,
            };
            await corrections.AddAsync(correction, cancellationToken).ConfigureAwait(false);
        }

        if (changes.Count > 0)
        {
            attendances.Update(attendance);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return presenter.Present(attendance);
    }

    private List<(string Field, string? Before, string? After)> Apply(ChildcareAttendance attendance, CorrectChildcareAttendanceCommand request)
    {
        List<(string Field, string? Before, string? After)> changes = [];
        if (request.Status is { HasValue: true, Value: { } status })
        {
            Track(changes, "status", attendance.Status, status);
            attendance.Status = status;
        }

        if (request.AbsenceReason.HasValue)
        {
            Track(changes, "absence_reason", attendance.AbsenceReason, request.AbsenceReason.Value);
            attendance.AbsenceReason = request.AbsenceReason.Value;
        }

        if (request.CheckInAt.HasValue)
        {
            Track(changes, "check_in_at", Text(attendance.CheckInAt), Text(request.CheckInAt.Value));
            attendance.CheckInAt = request.CheckInAt.Value;
        }

        if (request.CheckOutAt.HasValue)
        {
            Track(changes, "check_out_at", Text(attendance.CheckOutAt), Text(request.CheckOutAt.Value));
            attendance.CheckOutAt = request.CheckOutAt.Value;
        }

        if (request.Temperature.HasValue)
        {
            var before = Text(presenter.Temperature(attendance));
            var after = Text(request.Temperature.Value);
            Track(changes, "temperature", before, after);
            if (!string.Equals(before, after, StringComparison.Ordinal))
            {
                attendance.TemperatureProtected = presenter.Seal(request.Temperature.Value);
            }
        }

        return changes;
    }
}
