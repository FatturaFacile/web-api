// <copyright file="HrContractPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Contracts;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the contract endpoints.</summary>
public static class HrContractPayload
{
    /// <summary>Reads the body of <see cref="CreateContractCommand"/>.</summary>
    /// <param name="id">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateContractCommand> CreateAsync(Guid id, JsonElement body, IValidator<CreateContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateContractCommand
        {
            EmployeeId = id,
            NoticePeriodValue = reader.ReadInt(body, "notice_period_value"),
            NoticePeriodUnit = reader.ReadString(body, "notice_period_unit"),
            NoticePeriodEmployerValue = reader.ReadInt(body, "notice_period_employer_value"),
            NoticePeriodEmployerUnit = reader.ReadString(body, "notice_period_employer_unit"),
            NoticePeriodEmployeeValue = reader.ReadInt(body, "notice_period_employee_value"),
            NoticePeriodEmployeeUnit = reader.ReadString(body, "notice_period_employee_unit"),
            NoticePeriodBasis = reader.ReadString(body, "notice_period_basis"),
            InstallmentsPerYear = reader.ReadInt(body, "installments_per_year"),
            JobTitle = reader.ReadString(body, "job_title"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            ProbationEndDate = reader.ReadDateOnly(body, "probation_end_date"),
            CollectiveAgreement = reader.ReadString(body, "collective_agreement"),
            CollectiveAgreementId = reader.ReadGuid(body, "collective_agreement_id"),
            CollectiveAgreementLevelId = reader.ReadGuid(body, "collective_agreement_level_id"),
            LevelCode = reader.ReadString(body, "level_code"),
            Terms = reader.ReadStructure(body, "terms"),
            Notes = reader.ReadString(body, "notes"),
            ContractNumber = reader.ReadString(body, "contract_number"),
            ContractType = reader.ReadString(body, "contract_type"),
            EmploymentType = reader.ReadString(body, "employment_type"),
            JobGradeId = reader.ReadGuid(body, "job_grade_id"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            WeeklyHours = reader.ReadDecimal(body, "weekly_hours"),
            FtePercentage = reader.ReadDecimal(body, "fte_percentage"),
            BaseAnnualSalary = reader.ReadDecimal(body, "base_annual_salary"),
            HourlyRate = reader.ReadDecimal(body, "hourly_rate"),
            LoadedHourlyCost = reader.ReadDecimal(body, "loaded_hourly_cost"),
            Currency = reader.ReadString(body, "currency"),
            SalaryComponents = Components(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateContractCommand"/>.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateContractCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateContractCommand
        {
            Id = id,
            NoticePeriodValue = reader.ReadInt(body, "notice_period_value"),
            NoticePeriodUnit = reader.ReadString(body, "notice_period_unit"),
            NoticePeriodEmployerValue = reader.ReadInt(body, "notice_period_employer_value"),
            NoticePeriodEmployerUnit = reader.ReadString(body, "notice_period_employer_unit"),
            NoticePeriodEmployeeValue = reader.ReadInt(body, "notice_period_employee_value"),
            NoticePeriodEmployeeUnit = reader.ReadString(body, "notice_period_employee_unit"),
            NoticePeriodBasis = reader.ReadString(body, "notice_period_basis"),
            InstallmentsPerYear = reader.ReadInt(body, "installments_per_year"),
            JobTitle = reader.ReadString(body, "job_title"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            ProbationEndDate = reader.ReadDateOnly(body, "probation_end_date"),
            CollectiveAgreement = reader.ReadString(body, "collective_agreement"),
            CollectiveAgreementId = reader.ReadGuid(body, "collective_agreement_id"),
            CollectiveAgreementLevelId = reader.ReadGuid(body, "collective_agreement_level_id"),
            LevelCode = reader.ReadString(body, "level_code"),
            Terms = reader.ReadStructure(body, "terms"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AddSalaryComponentCommand"/>.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddSalaryComponentCommand> AddComponentAsync(Guid id, JsonElement body, IValidator<AddSalaryComponentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddSalaryComponentCommand
        {
            ContractId = id,
            WageTypeCode = reader.ReadString(body, "wage_type_code"),
            Description = reader.ReadString(body, "description"),
            Amount = reader.ReadDecimal(body, "amount"),
            Frequency = reader.ReadString(body, "frequency"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateSalaryComponentCommand"/>.</summary>
    /// <param name="id">The component.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateSalaryComponentCommand> UpdateComponentAsync(Guid id, JsonElement body, IValidator<UpdateSalaryComponentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSalaryComponentCommand
        {
            Id = id,
            WageTypeCode = reader.ReadString(body, "wage_type_code"),
            Description = reader.ReadString(body, "description"),
            Amount = reader.ReadDecimal(body, "amount"),
            Frequency = reader.ReadString(body, "frequency"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static List<SalaryComponentFields> Components(JsonFieldReader reader, JsonElement body)
    {
        var items = reader.ReadArray(body, "salary_components").Or(fallback: null) ?? [];
        return
        [
            .. items.Select((item, index) =>
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"salary_components.{index}.");
                return new SalaryComponentFields
                {
                    WageTypeCode = reader.ReadString(item, "wage_type_code", prefix + "wage_type_code"),
                    Description = reader.ReadString(item, "description", prefix + "description"),
                    Amount = reader.ReadDecimal(item, "amount", prefix + "amount"),
                    Frequency = reader.ReadString(item, "frequency", prefix + "frequency"),
                    ValidFrom = reader.ReadDateOnly(item, "valid_from", prefix + "valid_from"),
                    ValidTo = reader.ReadDateOnly(item, "valid_to", prefix + "valid_to"),
                };
            }),
        ];
    }
}
