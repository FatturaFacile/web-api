// <copyright file="GetChildAllowanceOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetChildAllowanceOverviewQuery"/>.</summary>
/// <param name="allowances">The child allowance service.</param>
/// <param name="employees">The employees.</param>
public sealed class GetChildAllowanceOverviewQueryHandler(ChildAllowances allowances, PayrollEmployees employees)
    : IRequestHandler<GetChildAllowanceOverviewQuery, ChildAllowanceOverviewDto>
{
    /// <inheritdoc/>
    public Task<ChildAllowanceOverviewDto> Handle(GetChildAllowanceOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildAllowanceOverviewDto> HandleCoreAsync(GetChildAllowanceOverviewQuery request, CancellationToken cancellationToken)
    {
        if (request.EmployeeId is { } employeeId)
        {
            var known = await employees.ByIdAsync([employeeId], cancellationToken).ConfigureAwait(false);
            if (!known.ContainsKey(employeeId))
            {
                throw PayrollErrors.EmployeeReferenceInvalid();
            }
        }

        return await allowances.OverviewAsync(request.Year!.Value, request.Month!.Value, request.EmployeeId, cancellationToken).ConfigureAwait(false);
    }
}
