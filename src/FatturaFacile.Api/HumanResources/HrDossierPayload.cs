// <copyright file="HrDossierPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.CrossBorder;
using FatturaFacile.Application.HumanResources.Dossier;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the dossier routes.</summary>
public static class HrDossierPayload
{
    /// <summary>Reads a CreateDossierCommand.</summary>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<CreateDossierCommand> CreateAsync(JsonElement body, IValidator<CreateDossierCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDossierCommand
        {
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            WorkEmail = reader.ReadString(body, "work_email"),
            EmployeeNumber = reader.ReadString(body, "employee_number"),
            Nationality = reader.ReadString(body, "nationality"),
            HireDate = reader.ReadDateOnly(body, "hire_date"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            LegalEntityId = reader.ReadGuid(body, "legal_entity_id"),
            TaxResidencyCountry = reader.ReadString(body, "tax_residency_country"),
            DomicileAddress = reader.ReadString(body, "domicile_address"),
            DomicilePostalCode = reader.ReadString(body, "domicile_postal_code"),
            DomicileCity = reader.ReadString(body, "domicile_city"),
            DomicileMunicipalityCode = reader.ReadString(body, "domicile_municipality_code"),
            IsWithin20KmBorderZone = reader.ReadBoolean(body, "is_within_20km_border_zone"),
            MaritalStatus = reader.ReadString(body, "marital_status"),
            DependentChildrenCount = reader.ReadInt(body, "dependent_children_count"),
            SwissAhvNumber = reader.ReadString(body, "swiss_ahv_number"),
            ItalianCodiceFiscale = reader.ReadString(body, "italian_codice_fiscale"),
            Iban = reader.ReadString(body, "iban"),
            BicSwift = reader.ReadString(body, "bic_swift"),
            BankName = reader.ReadString(body, "bank_name"),
            MedicalFitnessNotes = reader.ReadString(body, "medical_fitness_notes"),
            DisciplinaryNotes = reader.ReadString(body, "disciplinary_notes"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a UpdateDossierCommand.</summary>
    /// <param name="id">id.</param>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateDossierCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateDossierCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateDossierCommand
        {
            Id = id,
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            WorkEmail = reader.ReadString(body, "work_email"),
            EmployeeNumber = reader.ReadString(body, "employee_number"),
            Nationality = reader.ReadString(body, "nationality"),
            HireDate = reader.ReadDateOnly(body, "hire_date"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            LegalEntityId = reader.ReadGuid(body, "legal_entity_id"),
            TaxResidencyCountry = reader.ReadString(body, "tax_residency_country"),
            DomicileAddress = reader.ReadString(body, "domicile_address"),
            DomicilePostalCode = reader.ReadString(body, "domicile_postal_code"),
            DomicileCity = reader.ReadString(body, "domicile_city"),
            DomicileMunicipalityCode = reader.ReadString(body, "domicile_municipality_code"),
            IsWithin20KmBorderZone = reader.ReadBoolean(body, "is_within_20km_border_zone"),
            MaritalStatus = reader.ReadString(body, "marital_status"),
            DependentChildrenCount = reader.ReadInt(body, "dependent_children_count"),
            SwissAhvNumber = reader.ReadString(body, "swiss_ahv_number"),
            ItalianCodiceFiscale = reader.ReadString(body, "italian_codice_fiscale"),
            Iban = reader.ReadString(body, "iban"),
            BicSwift = reader.ReadString(body, "bic_swift"),
            BankName = reader.ReadString(body, "bank_name"),
            MedicalFitnessNotes = reader.ReadString(body, "medical_fitness_notes"),
            DisciplinaryNotes = reader.ReadString(body, "disciplinary_notes"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a RecordAmendmentCommand.</summary>
    /// <param name="id">id.</param>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<RecordAmendmentCommand> AmendmentAsync(Guid id, JsonElement body, IValidator<RecordAmendmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordAmendmentCommand
        {
            EmployeeId = id,
            EffectiveDate = reader.ReadDateOnly(body, "effective_date"),
            ChangeType = reader.ReadString(body, "change_type"),
            Reason = reader.ReadString(body, "reason"),
            ContractNumber = reader.ReadString(body, "contract_number"),
            ContractType = reader.ReadString(body, "contract_type"),
            FtePercentage = reader.ReadDecimal(body, "fte_percentage"),
            WeeklyHours = reader.ReadDecimal(body, "weekly_hours"),
            BaseAnnualSalary = reader.ReadDecimal(body, "base_annual_salary"),
            MonthlyGrossSalary = reader.ReadDecimal(body, "monthly_gross_salary"),
            HourlyRate = reader.ReadDecimal(body, "hourly_rate"),
            Currency = reader.ReadString(body, "currency"),
            WorkLocation = reader.ReadString(body, "work_location"),
            ChWithholdingTaxApplicable = reader.ReadBoolean(body, "ch_withholding_tax_applicable"),
            ChQuellensteuerTariffCode = reader.ReadString(body, "ch_quellensteuer_tariff_code"),
            ChBvgLppPlan = reader.ReadString(body, "ch_bvg_lpp_plan"),
            ChUvgLaaCategory = reader.ReadString(body, "ch_uvg_laa_category"),
            ChKtgIjmRate = reader.ReadDecimal(body, "ch_ktg_ijm_rate"),
            ItCcnlName = reader.ReadString(body, "it_ccnl_name"),
            ItCcnlLevel = reader.ReadString(body, "it_ccnl_level"),
            ItTfrDestination = reader.ReadString(body, "it_tfr_destination"),
            ItInpsMatricola = reader.ReadString(body, "it_inps_matricola"),
            ItInailPatCode = reader.ReadString(body, "it_inail_pat_code"),
            ItIrpefMunicipalSurchargeRate = reader.ReadDecimal(body, "it_irpef_municipal_surcharge_rate"),
            InstalmentsCount = reader.ReadInt(body, "instalments_count"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a SavePermitProfileCommand.</summary>
    /// <param name="id">id.</param>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<SavePermitProfileCommand> PermitAsync(Guid id, JsonElement body, IValidator<SavePermitProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePermitProfileCommand
        {
            EmployeeId = id,
            PermitType = reader.ReadString(body, "permit_type"),
            PermitNumber = reader.ReadString(body, "permit_number"),
            IssuingCanton = reader.ReadString(body, "issuing_canton"),
            IssueDate = reader.ReadDateOnly(body, "issue_date"),
            PermitExpiryDate = reader.ReadDateOnly(body, "permit_expiry_date"),
            RenewalSubmittedAt = reader.ReadDateOnly(body, "renewal_submitted_at"),
            CrossBorderRegime = reader.ReadString(body, "cross_border_regime"),
            FirstCrossBorderEmploymentDate = reader.ReadDateOnly(body, "first_cross_border_employment_date"),
            WeeklyReturnConfirmed = reader.ReadBoolean(body, "weekly_return_confirmed"),
            WeeklyReturnLastVerifiedAt = reader.ReadDateOnly(body, "weekly_return_last_verified_at"),
            RemoteWorkDaysCapPercent = reader.ReadDecimal(body, "remote_work_days_cap_percent"),
            AnnualWorkingDaysBaseline = reader.ReadInt(body, "annual_working_days_baseline"),
            RemoteWorkDaysUsedYtd = reader.ReadDecimal(body, "remote_work_days_used_ytd"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a AddRemoteWorkLogCommand.</summary>
    /// <param name="id">id.</param>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<AddRemoteWorkLogCommand> RemoteWorkAsync(Guid id, JsonElement body, IValidator<AddRemoteWorkLogCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddRemoteWorkLogCommand
        {
            EmployeeId = id,
            WorkDate = reader.ReadDateOnly(body, "work_date"),
            DayFraction = reader.ReadDecimal(body, "day_fraction"),
            Source = reader.ReadString(body, "source"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
