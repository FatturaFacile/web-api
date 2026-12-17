// <copyright file="Employee.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A person employed by the tenant: master data of the personnel file.</summary>
public sealed class Employee : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the linked platform user.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the employee number, unique within the tenant.</summary>
    public string EmployeeNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the first name.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Gets or sets the last name.</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>Gets or sets the display name.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the work e-mail address.</summary>
    public string WorkEmail { get; set; } = string.Empty;

    /// <summary>Gets or sets the private e-mail address, encrypted.</summary>
    public string? PersonalEmail { get; set; }

    /// <summary>Gets or sets the telephone number, encrypted.</summary>
    public string? Phone { get; set; }

    /// <summary>Gets or sets the nationality as a country code.</summary>
    public string Nationality { get; set; } = "IT";

    /// <summary>Gets or sets the department.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the team.</summary>
    public Guid? TeamId { get; set; }

    /// <summary>Gets or sets the business unit.</summary>
    public Guid? BusinessUnitId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the position held.</summary>
    public Guid? PositionId { get; set; }

    /// <summary>Gets or sets the job grade.</summary>
    public Guid? JobGradeId { get; set; }

    /// <summary>Gets or sets the manager, another employee.</summary>
    public Guid? ManagerId { get; set; }

    /// <summary>Gets or sets the employment status, see <see cref="EmploymentStatuses"/>.</summary>
    public string EmploymentStatus { get; set; } = EmploymentStatuses.Onboarding;

    /// <summary>Gets or sets the employment type.</summary>
    public string EmploymentType { get; set; } = "full_time";

    /// <summary>Gets or sets the hiring date.</summary>
    public DateOnly HireDate { get; set; }

    /// <summary>Gets or sets the end of the probation period.</summary>
    public DateOnly? ProbationEndDate { get; set; }

    /// <summary>Gets or sets the date the probation period was confirmed.</summary>
    public DateOnly? ConfirmationDate { get; set; }

    /// <summary>Gets or sets the termination date.</summary>
    public DateOnly? TerminationDate { get; set; }

    /// <summary>Gets or sets the reason of the termination.</summary>
    public string? TerminationReason { get; set; }

    /// <summary>Gets or sets the date of the last rehire.</summary>
    public DateOnly? RehireDate { get; set; }

    /// <summary>Gets or sets the gross annual salary.</summary>
    public decimal BaseAnnualSalary { get; set; }

    /// <summary>Gets or sets the hourly cost including employer contributions.</summary>
    public decimal HourlyCostRate { get; set; }

    /// <summary>Gets or sets the salary currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the full-time equivalent ratio.</summary>
    public decimal FteRatio { get; set; } = 1m;

    /// <summary>Gets or sets the approval status.</summary>
    public string ApprovalStatus { get; set; } = "approved";

    /// <summary>Gets or sets a value indicating whether a workflow locks the record.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets a value indicating whether the person is an EU, EEA or Swiss citizen.</summary>
    public bool? IsEuEeaChCitizen { get; set; }

    /// <summary>Gets or sets the start of the current status period.</summary>
    public DateOnly? StatusStartedOn { get; set; }

    /// <summary>Gets or sets the planned end of the current status period.</summary>
    public DateOnly? StatusEndsOn { get; set; }

    /// <summary>Gets or sets the reason of the current status period.</summary>
    public string? StatusReason { get; set; }

    /// <summary>Gets or sets the status held before the current status period.</summary>
    public string? StatusPrevious { get; set; }

    /// <summary>Gets or sets the emergency contact as JSON.</summary>
    public string? EmergencyContact { get; set; }

    /// <summary>Gets or sets the free metadata as a JSON object.</summary>
    public string? Metadata { get; set; }

    /// <summary>Gets or sets the legal entity.</summary>
    public Guid? LegalEntityId { get; set; }

    /// <summary>Gets or sets the country of tax residency.</summary>
    public string? TaxResidencyCountry { get; set; }

    /// <summary>Gets or sets the domicile address.</summary>
    public string? DomicileAddress { get; set; }

    /// <summary>Gets or sets the domicile postal code.</summary>
    public string? DomicilePostalCode { get; set; }

    /// <summary>Gets or sets the domicile city.</summary>
    public string? DomicileCity { get; set; }

    /// <summary>Gets or sets the ISTAT code of the domicile.</summary>
    public string? DomicileMunicipalityCode { get; set; }

    /// <summary>Gets or sets a value indicating whether the domicile is within 20 km of the border.</summary>
    public bool IsWithin20KmBorderZone { get; set; }

    /// <summary>Gets or sets the marital status.</summary>
    public string? MaritalStatus { get; set; }

    /// <summary>Gets or sets the number of dependent children.</summary>
    public int DependentChildrenCount { get; set; }

    /// <summary>Gets or sets the protected Swiss AHV number.</summary>
    public string? SwissAhvNumber { get; set; }

    /// <summary>Gets or sets the protected Italian tax code.</summary>
    public string? ItalianCodiceFiscale { get; set; }

    /// <summary>Gets or sets the protected IBAN.</summary>
    public string? Iban { get; set; }

    /// <summary>Gets or sets the BIC.</summary>
    public string? BicSwift { get; set; }

    /// <summary>Gets or sets the bank.</summary>
    public string? BankName { get; set; }

    /// <summary>Gets or sets the protected medical fitness notes.</summary>
    public string? MedicalFitnessNotes { get; set; }

    /// <summary>Gets or sets the protected disciplinary notes.</summary>
    public string? DisciplinaryNotes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
