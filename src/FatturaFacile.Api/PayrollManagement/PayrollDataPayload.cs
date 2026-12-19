// <copyright file="PayrollDataPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Api.PayrollManagement;

/// <summary>Reads the bodies of the absence, child and annual parameter endpoints of the payroll module.</summary>
public static class PayrollDataPayload
{
    /// <summary>Reads the body of <see cref="CreatePayrollAbsenceCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePayrollAbsenceCommand> AbsenceAsync(JsonElement body, IValidator<CreatePayrollAbsenceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePayrollAbsenceCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            AbsenceType = reader.ReadString(body, "absence_type"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            Percent = reader.ReadDecimal(body, "percent"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdatePayrollAbsenceCommand"/>.</summary>
    /// <param name="id">The absence.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePayrollAbsenceCommand> AbsenceChangeAsync(Guid id, JsonElement body, IValidator<UpdatePayrollAbsenceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePayrollAbsenceCommand
        {
            Id = id,
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            AbsenceType = reader.ReadString(body, "absence_type"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            Percent = reader.ReadDecimal(body, "percent"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreatePayrollChildCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePayrollChildCommand> ChildAsync(JsonElement body, IValidator<CreatePayrollChildCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePayrollChildCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            DateOfBirth = reader.ReadDateOnly(body, "date_of_birth"),
            InEducation = reader.ReadBoolean(body, "in_education"),
            EducationEndDate = reader.ReadDateOnly(body, "education_end_date"),
            AllowanceEligible = reader.ReadBoolean(body, "allowance_eligible"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdatePayrollChildCommand"/>.</summary>
    /// <param name="id">The child.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePayrollChildCommand> ChildChangeAsync(Guid id, JsonElement body, IValidator<UpdatePayrollChildCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePayrollChildCommand
        {
            Id = id,
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            DateOfBirth = reader.ReadDateOnly(body, "date_of_birth"),
            InEducation = reader.ReadBoolean(body, "in_education"),
            EducationEndDate = reader.ReadDateOnly(body, "education_end_date"),
            AllowanceEligible = reader.ReadBoolean(body, "allowance_eligible"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SavePayrollAnnualParametersCommand"/>.</summary>
    /// <param name="country">The country code of the route.</param>
    /// <param name="year">The calendar year of the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePayrollAnnualParametersCommand> AnnualParametersAsync(string country, int year, JsonElement body, IValidator<SavePayrollAnnualParametersCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePayrollAnnualParametersCommand
        {
            Country = country,
            Year = year,
            Parameters = reader.ReadDecimalMap(body, "parameters"),
            LegalReference = reader.ReadString(body, "legal_reference"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
