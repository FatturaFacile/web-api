// <copyright file="DossierValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Mail;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Field rules of a dossier.</summary>
public static class DossierValidation
{
    /// <summary>Checks the sent fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="names">The presence of names and email: required on creation.</param>
    public static void Check(ICollection<ValidationFailure> failures, DossierFields fields, Presence names)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "first_name", fields.FirstName, names, 100);
        ContractRules.Text(failures, "last_name", fields.LastName, names, 100);
        ContractRules.Text(failures, "work_email", fields.WorkEmail, names, 180);
        if (fields.WorkEmail.Or(fallback: null) is { Length: > 0 } email && !(MailAddress.TryCreate(email, out var address) && string.Equals(address.Address, email, StringComparison.Ordinal)))
        {
            ContractRules.Add(failures, "work_email", "The work email field must be a valid email address.");
        }

        ContractRules.Text(failures, "employee_number", fields.EmployeeNumber, Presence.Optional, 60);
        Country(failures, "nationality", fields.Nationality.Or(fallback: null));
        Country(failures, "tax_residency_country", fields.TaxResidencyCountry.Or(fallback: null));
        ContractRules.Text(failures, "domicile_address", fields.DomicileAddress, Presence.Optional, 255);
        ContractRules.Text(failures, "domicile_postal_code", fields.DomicilePostalCode, Presence.Optional, 20);
        ContractRules.Text(failures, "domicile_city", fields.DomicileCity, Presence.Optional, 120);
        ContractRules.Text(failures, "domicile_municipality_code", fields.DomicileMunicipalityCode, Presence.Optional, 20);
        ContractRules.Text(failures, "marital_status", fields.MaritalStatus, Presence.Optional, 32);
        if (fields.DependentChildrenCount.Or(fallback: null) is < 0 or > 30)
        {
            ContractRules.Add(failures, "dependent_children_count", "The dependent children count field must be between 0 and 30.");
        }

        ContractRules.Text(failures, "bic_swift", fields.BicSwift, Presence.Optional, 20);
        ContractRules.Text(failures, "bank_name", fields.BankName, Presence.Optional, 120);
        ContractRules.Text(failures, "medical_fitness_notes", fields.MedicalFitnessNotes, Presence.Optional, 4000);
        ContractRules.Text(failures, "disciplinary_notes", fields.DisciplinaryNotes, Presence.Optional, 4000);
        ContractRules.Text(failures, "reason", fields.Reason, Presence.Optional, 500);
        Identifiers(failures, fields);
    }

    private static void Identifiers(ICollection<ValidationFailure> failures, DossierFields fields)
    {
        if (fields.SwissAhvNumber.Or(fallback: null) is { Length: > 0 } ahv && !FiscalIdentifiers.IsSwissAhv(ahv))
        {
            ContractRules.Add(failures, "swiss_ahv_number", "The swiss ahv number is not valid.");
        }

        if (fields.ItalianCodiceFiscale.Or(fallback: null) is { Length: > 0 } code && !FiscalIdentifiers.IsItalianTaxCode(code))
        {
            ContractRules.Add(failures, "italian_codice_fiscale", "The italian codice fiscale is not valid.");
        }

        if (fields.Iban.Or(fallback: null) is { Length: > 0 } iban && !FiscalIdentifiers.IsIban(iban))
        {
            ContractRules.Add(failures, "iban", "The iban is not valid.");
        }
    }

    private static void Country(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (value is { Length: > 0 } && !(value.Length == 2 && value.All(char.IsAsciiLetter)))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a two letter country code.");
        }
    }
}
