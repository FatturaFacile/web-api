// <copyright file="DossierAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.CrossBorder;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Loads, masks and historicizes employee dossiers.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="profiles">The work permit profiles.</param>
/// <param name="viewers">The viewer resolution.</param>
/// <param name="protector">The field protector.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class DossierAccess(
    IRepository<Employee> employees,
    IRepository<EmploymentContract> contracts,
    IRepository<WorkPermitProfile> profiles,
    DossierViewerResolver viewers,
    ISecretProtector protector,
    IMapper mapper,
    TimeProvider clock)
{
    /// <summary>The value shown instead of a hidden field.</summary>
    public const string Mask = "\u2022\u2022\u2022\u2022\u2022\u2022\u2022\u2022";

    /// <summary>Gets today.</summary>
    public DateOnly Today => DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    /// <summary>Loads an employee.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employee.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The employee does not exist.</exception>
    public async Task<Employee> EmployeeAsync(Guid id, CancellationToken cancellationToken) =>
        await employees.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();

    /// <summary>Resolves what the current user may see.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The viewer.</returns>
    public Task<DossierViewer> ViewerAsync(CancellationToken cancellationToken) => viewers.ResolveAsync(cancellationToken);

    /// <summary>Protects a value.</summary>
    /// <param name="value">The clear value.</param>
    /// <returns>The protected value, or null.</returns>
    public string? Protect(string? value) => string.IsNullOrWhiteSpace(value) ? null : protector.Protect(value);

    /// <summary>Reveals a protected value.</summary>
    /// <param name="value">The protected value.</param>
    /// <returns>The clear value, or null.</returns>
    public string? Reveal(string? value) => value is null ? null : protector.Unprotect(value);

    /// <summary>Builds the masked dossiers of some employees.</summary>
    /// <param name="items">The employees.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossiers, in the same order.</returns>
    public Task<IReadOnlyList<EmployeeDossierDto>> ViewAsync(IReadOnlyList<Employee> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return ViewCoreAsync(items, cancellationToken);
    }

    /// <summary>Takes a snapshot of the dossier fields; the notes of restricted access are left out.</summary>
    /// <param name="employee">The employee.</param>
    /// <returns>The JSON snapshot.</returns>
    public string Snapshot(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["employee_code"] = employee.EmployeeNumber,
            ["first_name"] = employee.FirstName,
            ["last_name"] = employee.LastName,
            ["work_email"] = employee.WorkEmail,
            ["nationality"] = employee.Nationality,
            ["legal_entity_id"] = employee.LegalEntityId,
            ["department_id"] = employee.DepartmentId,
            ["hire_date"] = employee.HireDate,
            ["tax_residency_country"] = employee.TaxResidencyCountry,
            ["domicile_address"] = employee.DomicileAddress,
            ["domicile_postal_code"] = employee.DomicilePostalCode,
            ["domicile_city"] = employee.DomicileCity,
            ["domicile_municipality_code"] = employee.DomicileMunicipalityCode,
            ["is_within_20km_border_zone"] = employee.IsWithin20KmBorderZone,
            ["marital_status"] = employee.MaritalStatus,
            ["dependent_children_count"] = employee.DependentChildrenCount,
            ["swiss_ahv_number"] = Reveal(employee.SwissAhvNumber),
            ["italian_codice_fiscale"] = Reveal(employee.ItalianCodiceFiscale),
            ["iban"] = Reveal(employee.Iban),
            ["bic_swift"] = employee.BicSwift,
            ["bank_name"] = employee.BankName,
        });
    }

    private async Task<IReadOnlyList<EmployeeDossierDto>> ViewCoreAsync(IReadOnlyList<Employee> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(x => x.Id).ToList();
        var active = (await contracts.ListAsync(x => ids.Contains(x.EmployeeId) && x.IsActive, cancellationToken).ConfigureAwait(false)).ToLookup(x => x.EmployeeId);
        var permits = (await profiles.ListAsync(x => ids.Contains(x.EmployeeId), cancellationToken).ConfigureAwait(false)).ToLookup(x => x.EmployeeId);
        var viewer = await ViewerAsync(cancellationToken).ConfigureAwait(false);
        return [.. items.Select(x => View(x, viewer.LevelFor(x), active[x.Id].MaxBy(c => c.StartDate), permits[x.Id].FirstOrDefault()))];
    }

    private EmployeeDossierDto View(Employee employee, string level, EmploymentContract? contract, WorkPermitProfile? permit)
    {
        var personal = DossierViewerExtensions.ShowsPersonalData(level);
        var sensitive = string.Equals(level, DossierAccessLevels.Sensitive, StringComparison.Ordinal);
        string? Text(string? value) => personal ? value : Mask;
        return mapper.Map<EmployeeDossierDto>(employee) with
        {
            AccessLevel = level,
            DomicileAddress = Text(employee.DomicileAddress),
            MaritalStatus = Text(employee.MaritalStatus),
            SwissAhvNumber = personal ? Reveal(employee.SwissAhvNumber) : Mask,
            ItalianCodiceFiscale = personal ? Reveal(employee.ItalianCodiceFiscale) : Mask,
            Iban = personal ? Reveal(employee.Iban) : Mask,
            BicSwift = Text(employee.BicSwift),
            BankName = Text(employee.BankName),
            MedicalFitnessNotes = sensitive ? Reveal(employee.MedicalFitnessNotes) : null,
            DisciplinaryNotes = sensitive ? Reveal(employee.DisciplinaryNotes) : null,
            ActiveContract = contract is null ? null : Contract(contract, personal),
            PermitProfile = permit is null ? null : Permit(permit),
        };
    }

    private DossierContractDto Contract(EmploymentContract item, bool personal)
    {
        var view = mapper.Map<DossierContractDto>(item);
        return personal ? view : view with { BaseAnnualSalary = null, MonthlyGrossSalary = null, HourlyRate = null, ChQuellensteuerTariffCode = Mask };
    }

    private DossierPermitDto Permit(WorkPermitProfile profile) => mapper.Map<DossierPermitDto>(profile) with
    {
        TeleworkPercentageYtd = TeleworkRules.Percentage(profile),
        TeleworkAlertLevel = TeleworkRules.AlertLevel(profile),
    };
}
