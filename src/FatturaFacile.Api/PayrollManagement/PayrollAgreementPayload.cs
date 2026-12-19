// <copyright file="PayrollAgreementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Api.PayrollManagement;

/// <summary>Reads the bodies of the collective agreement, the work calendar and the salary declaration endpoints of the payroll module.</summary>
public static class PayrollAgreementPayload
{
    /// <summary>Reads the body of <see cref="SavePayrollAgreementCommand"/>.</summary>
    /// <param name="id">The agreement to change, none to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePayrollAgreementCommand> AgreementAsync(Guid? id, JsonElement body, IValidator<SavePayrollAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePayrollAgreementCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            WeeklyHours = reader.ReadDecimal(body, "weekly_hours"),
            Installments = reader.ReadInt(body, "installments"),
            FourteenthMonth = reader.ReadInt(body, "fourteenth_month"),
            EmployerInpsRatePercent = reader.ReadDecimal(body, "employer_inps_rate_percent"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SavePayrollAgreementLevelCommand"/>.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="levelId">The level to change, none to add one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePayrollAgreementLevelCommand> LevelAsync(Guid agreementId, Guid? levelId, JsonElement body, IValidator<SavePayrollAgreementLevelCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePayrollAgreementLevelCommand
        {
            AgreementId = agreementId,
            LevelId = levelId,
            Level = reader.ReadString(body, "level"),
            Description = reader.ReadString(body, "description"),
            MonthlyMinimum = reader.ReadDecimal(body, "monthly_minimum"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveWorkCalendarCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveWorkCalendarCommand> WorkCalendarAsync(JsonElement body, IValidator<SaveWorkCalendarCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "months");
        Optional<IReadOnlyList<WorkCalendarMonthInput>?> months = default;
        if (items.HasValue)
        {
            months = items.Value is { } elements
                ? new Optional<IReadOnlyList<WorkCalendarMonthInput>?>([.. elements.Select((element, index) => ReadMonth(reader, element, index))])
                : new Optional<IReadOnlyList<WorkCalendarMonthInput>?>(value: null);
        }

        var command = new SaveWorkCalendarCommand { AgreementCode = reader.ReadString(body, "agreement_code"), Months = months };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ValidateSalaryDeclarationQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The request validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    public static Task<ValidateSalaryDeclarationQuery> SalaryDeclarationAsync(JsonElement body, IValidator<ValidateSalaryDeclarationQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new ValidateSalaryDeclarationQuery
        {
            Year = reader.ReadInt(body, "year"),
            Xml = reader.ReadString(body, "xml"),
            Version = reader.ReadString(body, "version"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    private static WorkCalendarMonthInput ReadMonth(JsonFieldReader reader, JsonElement element, int index)
    {
        var item = element.ValueKind == JsonValueKind.Object ? element : JsonSerializer.SerializeToElement(new Dictionary<string, object?>(StringComparer.Ordinal));
        var prefix = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"months.{index}.");
        return new WorkCalendarMonthInput
        {
            Year = reader.ReadInt(item, "year", prefix + "year"),
            Month = reader.ReadInt(item, "month", prefix + "month"),
            PlannedHours = reader.ReadDecimal(item, "planned_hours", prefix + "planned_hours"),
        };
    }
}
