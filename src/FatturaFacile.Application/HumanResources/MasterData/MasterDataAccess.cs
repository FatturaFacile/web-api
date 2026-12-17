// <copyright file="MasterDataAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Finds the employee of a master data request, protects its secrets, builds the views and records the changes.</summary>
/// <param name="employees">The employees.</param>
/// <param name="protector">The protector of phone and permit numbers.</param>
/// <param name="audit">The audit.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class MasterDataAccess(IRepository<Employee> employees, ISecretProtector protector, HrAudit audit, IMapper mapper, TimeProvider clock)
{
    /// <summary>Finds the employee.</summary>
    /// <param name="id">The employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No employee has this identifier.</exception>
    public async Task<Employee> EmployeeAsync(Guid id, CancellationToken cancellationToken) =>
        await employees.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();

    /// <summary>Protects a value before it is stored.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The protected value, or null when nothing was sent.</returns>
    public string? Protect(string? value) => string.IsNullOrWhiteSpace(value) ? null : protector.Protect(value);

    /// <summary>Builds the view of a contact.</summary>
    /// <param name="contact">The contact.</param>
    /// <returns>The view.</returns>
    public EmergencyContactDto View(EmergencyContact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return mapper.Map<EmergencyContactDto>(contact) with
        {
            Phone = protector.Unprotect(contact.Phone),
            AlternatePhone = contact.AlternatePhone is null ? null : protector.Unprotect(contact.AlternatePhone),
        };
    }

    /// <summary>Builds the view of a permit.</summary>
    /// <param name="permit">The permit.</param>
    /// <returns>The view.</returns>
    public ResidencePermitDto View(ResidencePermit permit)
    {
        ArgumentNullException.ThrowIfNull(permit);
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        return mapper.Map<ResidencePermitDto>(permit) with
        {
            PermitNumber = permit.PermitNumber is null ? null : protector.Unprotect(permit.PermitNumber),
            IsExpired = permit.ExpiresOn < today,
        };
    }

    /// <summary>Records a change in the audit ledger, without the personal data.</summary>
    /// <param name="action">The action.</param>
    /// <param name="resourceType">The type of the record.</param>
    /// <param name="resourceId">The record.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendAsync(string action, string resourceType, Guid resourceId, Guid employeeId, CancellationToken cancellationToken) =>
        audit.AppendAsync(action, resourceType, resourceId, new Dictionary<string, object?>(StringComparer.Ordinal) { ["employee_id"] = employeeId }, cancellationToken);
}
