// <copyright file="DeleteEmployeeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Handles <see cref="DeleteEmployeeCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteEmployeeCommandHandler(IRepository<Employee> employees, HrAudit audit, IUnitOfWork unitOfWork) : IRequestHandler<DeleteEmployeeCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        employees.Remove(employee);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["employee_number"] = employee.EmployeeNumber };
        await audit.AppendAsync("HR_EMPLOYEE_ARCHIVED", nameof(Employee), employee.Id, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
