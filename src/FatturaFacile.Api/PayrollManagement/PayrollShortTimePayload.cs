// <copyright file="PayrollShortTimePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Api.PayrollManagement;

/// <summary>Reads the bodies of the short-time work routes.</summary>
public static class PayrollShortTimePayload
{
    private static readonly JsonElement EmptyObject = JsonElement.Parse("{}");

    /// <summary>Reads the body of a new case.</summary>
    /// <param name="body">The body, when one was sent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveShortTimeCaseCommand> CaseAsync(JsonElement? body, IValidator<SaveShortTimeCaseCommand> validator, CancellationToken cancellationToken)
    {
        var json = Body(body);
        var reader = new JsonFieldReader();
        var command = new SaveShortTimeCaseCommand
        {
            Kind = reader.ReadString(json, "kind"),
            DepartmentId = reader.ReadGuid(json, "department_id"),
            Cause = reader.ReadString(json, "cause"),
            NotifiedOn = reader.ReadDateOnly(json, "notified_on"),
            IsUrgent = reader.ReadBoolean(json, "is_urgent"),
            StartsOn = reader.ReadDateOnly(json, "starts_on"),
            EndsOn = reader.ReadDateOnly(json, "ends_on"),
            AuthorityReference = reader.ReadString(json, "authority_reference"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a claim to calculate.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body, when one was sent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CalculateShortTimeClaimCommand> ClaimAsync(Guid id, JsonElement? body, IValidator<CalculateShortTimeClaimCommand> validator, CancellationToken cancellationToken)
    {
        var json = Body(body);
        var reader = new JsonFieldReader();
        var command = new CalculateShortTimeClaimCommand
        {
            Id = id,
            Year = reader.ReadInt(json, "year"),
            Month = reader.ReadInt(json, "month"),
            Employees = reader.ReadArray(json, "employees").Value?.Select((item, index) => new ShortTimeEmployeeInput(
                reader.ReadGuid(item, "employee_id", Path(index, "employee_id")).Value,
                reader.ReadDecimal(item, "target_hours", Path(index, "target_hours")).Value,
                reader.ReadDecimal(item, "worked_hours", Path(index, "worked_hours")).Value,
                reader.ReadDecimal(item, "absence_hours", Path(index, "absence_hours")).Value,
                reader.ReadDecimal(item, "overtime_hours", Path(index, "overtime_hours")).Value,
                reader.ReadDecimal(item, "regular_allowances", Path(index, "regular_allowances")).Value,
                reader.ReadBoolean(item, "consented", Path(index, "consented")).Value)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RecordShortTimeReimbursementCommand"/>.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<RecordShortTimeReimbursementCommand> ReimbursementAsync(Guid id, JsonElement? body, IValidator<RecordShortTimeReimbursementCommand> validator, CancellationToken cancellationToken)
    {
        var json = Body(body);
        var reader = new JsonFieldReader();
        var command = new RecordShortTimeReimbursementCommand
        {
            Id = id,
            Amount = reader.ReadDecimal(json, "amount"),
            PaidOn = reader.ReadDateOnly(json, "paid_on"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static JsonElement Body(JsonElement? sent) => sent is { ValueKind: JsonValueKind.Object } json ? json : EmptyObject;

    private static string Path(int index, string field) => string.Create(CultureInfo.InvariantCulture, $"employees.{index}.{field}");
}
