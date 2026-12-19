// <copyright file="GetEmployeeProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetEmployeeProfileQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetEmployeeProfileQueryHandler(PayrollEmployees employees, FrontierProfiles frontier, IMapper mapper) : IRequestHandler<GetEmployeeProfileQuery, PayrollEmployeeProfileDto>
{
    /// <inheritdoc/>
    public Task<PayrollEmployeeProfileDto> Handle(GetEmployeeProfileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollEmployeeProfileDto> HandleCoreAsync(GetEmployeeProfileQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var profile = await frontier.FindAsync(employee.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.ProfileNotFound();
        return mapper.Map<PayrollEmployeeProfileDto>(profile);
    }
}
