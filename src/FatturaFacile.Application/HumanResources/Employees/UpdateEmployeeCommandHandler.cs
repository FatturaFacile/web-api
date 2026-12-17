// <copyright file="UpdateEmployeeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Handles <see cref="UpdateEmployeeCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="protector">The protector.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateEmployeeCommandHandler(IRepository<Employee> employees, ISecretProtector protector, HrAudit audit, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<UpdateEmployeeCommand, EmployeeDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDto> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Json(JsonElement? value) => value is { ValueKind: not JsonValueKind.Null } element ? element.GetRawText() : null;

    private string? Protect(string? value) => string.IsNullOrWhiteSpace(value) ? null : protector.Protect(value);

    private void Apply(Employee employee, UpdateEmployeeCommand request)
    {
        employee.FirstName = request.FirstName.Or(fallback: null)?.Trim() ?? employee.FirstName;
        employee.LastName = request.LastName.Or(fallback: null)?.Trim() ?? employee.LastName;
        employee.FullName = $"{employee.FirstName} {employee.LastName}";
        if (request.Phone.HasValue)
        {
            employee.Phone = Protect(request.Phone.Value);
        }

        if (request.PersonalEmail.HasValue)
        {
            employee.PersonalEmail = Protect(request.PersonalEmail.Value);
        }

        if (request.EmergencyContact.HasValue)
        {
            employee.EmergencyContact = Json(request.EmergencyContact.Value);
        }

        if (request.Metadata.HasValue)
        {
            employee.Metadata = Json(request.Metadata.Value);
        }

        if (request.IsEuEeaChCitizen.HasValue)
        {
            employee.IsEuEeaChCitizen = request.IsEuEeaChCitizen.Value;
        }
    }

    private async Task<EmployeeDto> HandleCoreAsync(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        Apply(employee, request);
        employees.Update(employee);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["employee_number"] = employee.EmployeeNumber };
        await audit.AppendAsync("HR_EMPLOYEE_UPDATED", nameof(Employee), employee.Id, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EmployeeDto>(employee);
    }
}
