// <copyright file="EmployeeDossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>An employee dossier, masked according to the access of the caller.</summary>
public sealed record EmployeeDossierDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the legal entity.</summary>
    public Guid? LegalEntityId { get; init; }

    /// <summary>Gets the employee number.</summary>
    public string EmployeeCode { get; init; } = string.Empty;

    /// <summary>Gets the first name.</summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>Gets the last name.</summary>
    public string LastName { get; init; } = string.Empty;

    /// <summary>Gets the work email.</summary>
    public string WorkEmail { get; init; } = string.Empty;

    /// <summary>Gets the employment status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the country of tax residency.</summary>
    public string? TaxResidencyCountry { get; init; }

    /// <summary>Gets the address, hidden from callers without access.</summary>
    public string? DomicileAddress { get; init; }

    /// <summary>Gets the postal code.</summary>
    public string? DomicilePostalCode { get; init; }

    /// <summary>Gets the city.</summary>
    public string? DomicileCity { get; init; }

    /// <summary>Gets the municipality code.</summary>
    public string? DomicileMunicipalityCode { get; init; }

    /// <summary>Gets a value indicating whether the domicile is in the border zone.</summary>
    [JsonPropertyName("is_within_20km_border_zone")]
    public bool IsWithin20KmBorderZone { get; init; }

    /// <summary>Gets the marital status, hidden from callers without access.</summary>
    public string? MaritalStatus { get; init; }

    /// <summary>Gets the number of dependent children.</summary>
    public int DependentChildrenCount { get; init; }

    /// <summary>Gets the AHV number or the mask.</summary>
    public string? SwissAhvNumber { get; init; }

    /// <summary>Gets the tax code or the mask.</summary>
    public string? ItalianCodiceFiscale { get; init; }

    /// <summary>Gets the IBAN or the mask.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the BIC or the mask.</summary>
    public string? BicSwift { get; init; }

    /// <summary>Gets the bank or the mask.</summary>
    public string? BankName { get; init; }

    /// <summary>Gets the medical fitness notes, only with sensitive access.</summary>
    public string? MedicalFitnessNotes { get; init; }

    /// <summary>Gets the disciplinary notes, only with sensitive access.</summary>
    public string? DisciplinaryNotes { get; init; }

    /// <summary>Gets the access level applied.</summary>
    public string AccessLevel { get; init; } = string.Empty;

    /// <summary>Gets the active contract.</summary>
    public DossierContractDto? ActiveContract { get; init; }

    /// <summary>Gets the work permit.</summary>
    public DossierPermitDto? PermitProfile { get; init; }
}
