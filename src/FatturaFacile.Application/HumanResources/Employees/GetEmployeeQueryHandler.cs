// <copyright file="GetEmployeeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Handles <see cref="GetEmployeeQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetEmployeeQueryHandler(IRepository<Employee> employees, HrAudit audit, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetEmployeeQuery, EmployeeDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDto> Handle(GetEmployeeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDto> HandleCoreAsync(GetEmployeeQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        await audit.ReadAsync(employee.Id.ToString("D"), "viewed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EmployeeDto>(employee);
    }
}
