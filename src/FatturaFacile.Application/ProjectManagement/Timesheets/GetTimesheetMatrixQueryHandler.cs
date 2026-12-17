// <copyright file="GetTimesheetMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="GetTimesheetMatrixQuery"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="reader">The reader.</param>
public sealed class GetTimesheetMatrixQueryHandler(TimesheetAccess access, MatrixReader reader)
    : IRequestHandler<GetTimesheetMatrixQuery, MatrixDto>
{
    /// <inheritdoc/>
    public Task<MatrixDto> Handle(GetTimesheetMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MatrixDto> HandleCoreAsync(GetTimesheetMatrixQuery request, CancellationToken cancellationToken)
    {

        var userId = await access.ReadableAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(userId, IsoWeek.Parse(request.Week), cancellationToken).ConfigureAwait(false);
    }
}
