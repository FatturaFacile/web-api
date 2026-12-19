// <copyright file="PayrollWorkforcePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Api.PayrollManagement;

/// <summary>Reads the bodies of the variable input, legal parameter, frontier nights and hiring simulation endpoints of the payroll module.</summary>
public static class PayrollWorkforcePayload
{
    /// <summary>Reads the body of <see cref="CreatePayrollInputCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePayrollInputCommand> InputAsync(JsonElement body, IValidator<CreatePayrollInputCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePayrollInputCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            WageTypeCode = reader.ReadString(body, "wage_type_code"),
            Year = reader.ReadInt(body, "year"),
            Month = reader.ReadInt(body, "month"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            Rate = reader.ReadDecimal(body, "rate"),
            Amount = reader.ReadDecimal(body, "amount"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdatePayrollInputCommand"/>.</summary>
    /// <param name="id">The input.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePayrollInputCommand> InputChangeAsync(Guid id, JsonElement body, IValidator<UpdatePayrollInputCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePayrollInputCommand
        {
            Id = id,
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            WageTypeCode = reader.ReadString(body, "wage_type_code"),
            Year = reader.ReadInt(body, "year"),
            Month = reader.ReadInt(body, "month"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            Rate = reader.ReadDecimal(body, "rate"),
            Amount = reader.ReadDecimal(body, "amount"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SavePayrollLegalParametersCommand"/>.</summary>
    /// <param name="topic">The topic of the route.</param>
    /// <param name="year">The calendar year of the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePayrollLegalParametersCommand> LegalParametersAsync(string topic, int year, JsonElement body, IValidator<SavePayrollLegalParametersCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePayrollLegalParametersCommand
        {
            Topic = topic,
            Year = year,
            Parameters = reader.ReadDecimalMap(body, "parameters"),
            Source = reader.ReadString(body, "source"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveFrontierNightsCommand"/>.</summary>
    /// <param name="employeeId">The employee of the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveFrontierNightsCommand> NightsAsync(Guid employeeId, JsonElement body, IValidator<SaveFrontierNightsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveFrontierNightsCommand
        {
            EmployeeId = employeeId,
            Year = reader.ReadInt(body, "year"),
            NightsAway = reader.ReadInt(body, "nights_away"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SimulateHiringQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<SimulateHiringQuery> HiringAsync(JsonElement body, IValidator<SimulateHiringQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new SimulateHiringQuery
        {
            Year = reader.ReadInt(body, "year"),
            AnnualGross = reader.ReadDecimal(body, "annual_gross"),
            TargetNetMonthly = reader.ReadDecimal(body, "target_net_monthly"),
            DateOfBirth = reader.ReadDate(body, "date_of_birth"),
            FteRatio = reader.ReadDecimal(body, "fte_ratio"),
            SalaryInstallmentsPerYear = reader.ReadInt(body, "salary_installments_per_year"),
            WithholdingTaxRatePercent = reader.ReadDecimal(body, "withholding_tax_rate_percent"),
            PensionFundEmployeeRatePercent = reader.ReadDecimal(body, "pension_fund_employee_rate_percent"),
            ResidenceCountry = reader.ReadString(body, "residence_country"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }
}
