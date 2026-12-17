// <copyright file="GetReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="GetReconciliationQuery"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="attendance">The attendance.</param>
public sealed class GetReconciliationQueryHandler(TimesheetAccess access, AttendanceReconciliation attendance)
    : IRequestHandler<GetReconciliationQuery, ReconciliationDto>
{
    /// <inheritdoc/>
    public Task<ReconciliationDto> Handle(GetReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReconciliationDto> HandleCoreAsync(GetReconciliationQuery request, CancellationToken cancellationToken)
    {

        var userId = await access.ReadableAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var from = DateOnly.ParseExact(request.From!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var to = DateOnly.ParseExact(request.To!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        return await attendance.ReconcileAsync(userId, from, to, cancellationToken).ConfigureAwait(false);
    }
}
