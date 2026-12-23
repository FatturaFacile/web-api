// <copyright file="GetEmployeesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DTOs;
using FatturaFacile.Application.Payroll.Employees;
using MediatR;

namespace FatturaFacile.Application.Features.Payroll.Queries;

/// <summary>
/// Handler for <see cref="GetEmployeesQuery"/>.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="GetEmployeesQueryHandler"/> class.
/// </remarks>
/// <param name="employeeStore">The payroll employees.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class GetEmployeesQueryHandler(IPayrollEmployeeStore employeeStore, IMapper mapper) : IRequestHandler<GetEmployeesQuery, IReadOnlyList<HrEmployeeDto>>
{

    /// <inheritdoc/>
    public async Task<IReadOnlyList<HrEmployeeDto>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var employees = await employeeStore.ListAsync(cancellationToken).ConfigureAwait(false);

        return
        [
            .. employees
                .Where(static e => string.Equals(e.EmploymentStatus, "active", StringComparison.Ordinal))
                .OrderBy(static e => e.LastName, StringComparer.Ordinal)
                .ThenBy(static e => e.FirstName, StringComparer.Ordinal)
                .Select(mapper.Map<HrEmployeeDto>),
        ];
    }
}
