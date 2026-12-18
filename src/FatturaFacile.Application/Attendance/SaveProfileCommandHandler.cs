// <copyright file="SaveProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="SaveProfileCommand"/>.</summary>
/// <param name="directory">The employees.</param>
/// <param name="writer">The writer of the profile.</param>
/// <param name="rules">The labour rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveProfileCommandHandler(AttendanceDirectory directory, AttendanceProfileWriter writer, AttendanceProfiles rules, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveProfileCommand, AttProfileDto>
{
    /// <inheritdoc/>
    public Task<AttProfileDto> Handle(SaveProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttProfileDto> HandleCoreAsync(SaveProfileCommand request, CancellationToken cancellationToken)
    {
        var employee = await directory.SummaryAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        await writer.ApplyAsync(request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var computed = await rules.RulesAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return AttendanceViews.Profile(computed) with { Employee = employee };
    }
}
