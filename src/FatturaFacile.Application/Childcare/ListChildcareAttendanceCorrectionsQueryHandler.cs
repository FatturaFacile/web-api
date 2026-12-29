// <copyright file="ListChildcareAttendanceCorrectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the corrections of an attendance.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="attendances">The attendances.</param>
/// <param name="corrections">The corrections.</param>
/// <param name="presenter">The attendance presenter.</param>
public sealed class ListChildcareAttendanceCorrectionsQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareAttendance> attendances,
    IRepository<ChildcareAttendanceCorrection> corrections,
    ChildcareAttendancePresenter presenter)
    : IRequestHandler<ListChildcareAttendanceCorrectionsQuery, IReadOnlyList<ChildcareAttendanceCorrectionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareAttendanceCorrectionDto>> Handle(ListChildcareAttendanceCorrectionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareAttendanceCorrectionDto>> HandleCoreAsync(ListChildcareAttendanceCorrectionsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        if (!await attendances.AnyAsync(a => a.Id == request.Id, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.NotFound();
        }

        var found = await corrections.ListAsync(c => c.AttendanceId == request.Id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id).Select(presenter.Present)];
    }
}
