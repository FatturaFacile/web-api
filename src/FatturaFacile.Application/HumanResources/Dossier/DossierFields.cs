// <copyright file="DossierFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>The writable fields of a dossier; only the sent ones are applied.</summary>
public abstract record DossierFields
{
    /// <summary>Gets the first name.</summary>
    public Optional<string?> FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public Optional<string?> LastName { get; init; }

    /// <summary>Gets the work email.</summary>
    public Optional<string?> WorkEmail { get; init; }

    /// <summary>Gets the employee number.</summary>
    public Optional<string?> EmployeeNumber { get; init; }

    /// <summary>Gets the nationality.</summary>
    public Optional<string?> Nationality { get; init; }

    /// <summary>Gets the hire date.</summary>
    public Optional<DateOnly?> HireDate { get; init; }

    /// <summary>Gets the department id.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the legal entity id.</summary>
    public Optional<Guid?> LegalEntityId { get; init; }

    /// <summary>Gets the tax residency country.</summary>
    public Optional<string?> TaxResidencyCountry { get; init; }

    /// <summary>Gets the domicile address.</summary>
    public Optional<string?> DomicileAddress { get; init; }

    /// <summary>Gets the domicile postal code.</summary>
    public Optional<string?> DomicilePostalCode { get; init; }

    /// <summary>Gets the domicile city.</summary>
    public Optional<string?> DomicileCity { get; init; }

    /// <summary>Gets the domicile municipality code.</summary>
    public Optional<string?> DomicileMunicipalityCode { get; init; }

    /// <summary>Gets the is within20 km border zone.</summary>
    public Optional<bool?> IsWithin20KmBorderZone { get; init; }

    /// <summary>Gets the marital status.</summary>
    public Optional<string?> MaritalStatus { get; init; }

    /// <summary>Gets the dependent children count.</summary>
    public Optional<int?> DependentChildrenCount { get; init; }

    /// <summary>Gets the swiss ahv number.</summary>
    public Optional<string?> SwissAhvNumber { get; init; }

    /// <summary>Gets the italian codice fiscale.</summary>
    public Optional<string?> ItalianCodiceFiscale { get; init; }

    /// <summary>Gets the iban.</summary>
    public Optional<string?> Iban { get; init; }

    /// <summary>Gets the bic swift.</summary>
    public Optional<string?> BicSwift { get; init; }

    /// <summary>Gets the bank name.</summary>
    public Optional<string?> BankName { get; init; }

    /// <summary>Gets the medical fitness notes.</summary>
    public Optional<string?> MedicalFitnessNotes { get; init; }

    /// <summary>Gets the disciplinary notes.</summary>
    public Optional<string?> DisciplinaryNotes { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
