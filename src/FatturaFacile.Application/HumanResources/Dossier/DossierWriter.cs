// <copyright file="DossierWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Applies the sent fields to an employee, with the lookups and restrictions of a write.</summary>
/// <param name="employees">The employees.</param>
/// <param name="municipalities">The border municipalities.</param>
/// <param name="access">The dossier access.</param>
public sealed class DossierWriter(IRepository<Employee> employees, IRepository<BorderMunicipality> municipalities, DossierAccess access)
{
    /// <summary>Applies the fields.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(Employee employee, DossierFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(employee, fields, cancellationToken);
    }

    private static void ApplyPlain(Employee employee, DossierFields fields)
    {
        employee.FirstName = fields.FirstName.Or(fallback: null) ?? employee.FirstName;
        employee.LastName = fields.LastName.Or(fallback: null) ?? employee.LastName;
        employee.FullName = $"{employee.FirstName} {employee.LastName}";
        employee.WorkEmail = fields.WorkEmail.Or(fallback: null) ?? employee.WorkEmail;
        employee.Nationality = fields.Nationality.Or(fallback: null)?.ToUpperInvariant() ?? employee.Nationality;
        employee.HireDate = fields.HireDate.Or(fallback: null) ?? employee.HireDate;
        employee.DepartmentId = fields.DepartmentId.Or(employee.DepartmentId);
        employee.LegalEntityId = fields.LegalEntityId.Or(employee.LegalEntityId);
        employee.TaxResidencyCountry = fields.TaxResidencyCountry.HasValue ? fields.TaxResidencyCountry.Value?.ToUpperInvariant() : employee.TaxResidencyCountry;
        employee.DomicileAddress = fields.DomicileAddress.Or(employee.DomicileAddress);
        employee.DomicilePostalCode = fields.DomicilePostalCode.Or(employee.DomicilePostalCode);
        employee.DomicileCity = fields.DomicileCity.Or(employee.DomicileCity);
        employee.DomicileMunicipalityCode = fields.DomicileMunicipalityCode.Or(employee.DomicileMunicipalityCode);
        employee.MaritalStatus = fields.MaritalStatus.Or(employee.MaritalStatus);
        employee.DependentChildrenCount = fields.DependentChildrenCount.Or(fallback: null) ?? employee.DependentChildrenCount;
        employee.BicSwift = fields.BicSwift.Or(employee.BicSwift);
        employee.BankName = fields.BankName.Or(employee.BankName);
    }

    private void ApplyProtected(Employee employee, DossierFields fields)
    {
        if (fields.SwissAhvNumber.HasValue)
        {
            employee.SwissAhvNumber = access.Protect(fields.SwissAhvNumber.Value);
        }

        if (fields.ItalianCodiceFiscale.HasValue)
        {
            employee.ItalianCodiceFiscale = access.Protect(fields.ItalianCodiceFiscale.Value?.ToUpperInvariant());
        }

        if (fields.Iban.HasValue)
        {
            employee.Iban = access.Protect(fields.Iban.Value is { } iban ? FiscalIdentifiers.Compact(iban) : null);
        }

        if (fields.MedicalFitnessNotes.HasValue)
        {
            employee.MedicalFitnessNotes = access.Protect(fields.MedicalFitnessNotes.Value);
        }

        if (fields.DisciplinaryNotes.HasValue)
        {
            employee.DisciplinaryNotes = access.Protect(fields.DisciplinaryNotes.Value);
        }
    }

    private async Task ApplyCoreAsync(Employee employee, DossierFields fields, CancellationToken cancellationToken)
    {
        if (fields.MedicalFitnessNotes.HasValue || fields.DisciplinaryNotes.HasValue)
        {
            var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
            if (!viewer.Sensitive)
            {
                throw new ForbiddenAccessException();
            }
        }

        if (fields.EmployeeNumber.Or(fallback: null) is { Length: > 0 } number && !string.Equals(number, employee.EmployeeNumber, StringComparison.Ordinal))
        {
            if (await employees.AnyAsync(x => x.EmployeeNumber == number, cancellationToken).ConfigureAwait(false))
            {
                throw HrErrors.EmployeeNumberExists();
            }

            employee.EmployeeNumber = number;
        }

        ApplyPlain(employee, fields);
        ApplyProtected(employee, fields);
        if (fields.IsWithin20KmBorderZone.Or(fallback: null) is { } within)
        {
            employee.IsWithin20KmBorderZone = within;
        }
        else if (fields.DomicileMunicipalityCode.HasValue)
        {
            var code = employee.DomicileMunicipalityCode;
            employee.IsWithin20KmBorderZone = code is not null && await municipalities.AnyAsync(x => x.IstatCode == code && x.IsWithin20Km, cancellationToken).ConfigureAwait(false);
        }
    }
}
