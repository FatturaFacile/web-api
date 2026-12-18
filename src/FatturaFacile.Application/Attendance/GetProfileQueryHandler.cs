// <copyright file="GetProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="GetProfileQuery"/>.</summary>
/// <param name="directory">The employees.</param>
/// <param name="rules">The labour rules.</param>
public sealed class GetProfileQueryHandler(AttendanceDirectory directory, AttendanceProfiles rules) : IRequestHandler<GetProfileQuery, AttProfileDto>
{
    /// <inheritdoc/>
    public Task<AttProfileDto> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttProfileDto> HandleCoreAsync(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var employee = await directory.SummaryAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var computed = await rules.RulesAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return AttendanceViews.Profile(computed) with { Employee = employee };
    }
}
