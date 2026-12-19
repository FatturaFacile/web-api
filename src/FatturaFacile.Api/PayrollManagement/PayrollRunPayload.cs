// <copyright file="PayrollRunPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Api.PayrollManagement;

/// <summary>Reads the bodies of the payroll run routes.</summary>
public static class PayrollRunPayload
{
    private static readonly JsonElement EmptyObject = JsonElement.Parse("{}");

    /// <summary>Reads the body of a calculation; a missing body is an empty one.</summary>
    /// <param name="body">The body, when one was sent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CalculatePayrollMonthCommand> CalculateAsync(JsonElement? body, IValidator<CalculatePayrollMonthCommand> validator, CancellationToken cancellationToken)
    {
        var json = Body(body);
        var reader = new JsonFieldReader();
        var command = new CalculatePayrollMonthCommand
        {
            Year = reader.ReadInt(json, "year"),
            Month = reader.ReadInt(json, "month"),
            PaymentDate = reader.ReadDateOnly(json, "payment_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a preview.</summary>
    /// <param name="body">The body, when one was sent.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewPayrollQuery> PreviewAsync(JsonElement? body, IValidator<PreviewPayrollQuery> validator, CancellationToken cancellationToken)
    {
        var json = Body(body);
        var reader = new JsonFieldReader();
        var query = new PreviewPayrollQuery
        {
            EmployeeId = reader.ReadGuid(json, "employee_id"),
            TargetMonth = reader.ReadDateOnly(json, "target_month"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of a simulation.</summary>
    /// <param name="body">The body, when one was sent.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<SimulatePayrollQuery> SimulateAsync(JsonElement? body, IValidator<SimulatePayrollQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new SimulatePayrollQuery { EmployeeId = reader.ReadGuid(Body(body), "employee_id") };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the reason of a reopening.</summary>
    /// <param name="id">The run.</param>
    /// <param name="body">The body, when one was sent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReopenPayrollMonthCommand> ReopenAsync(Guid id, JsonElement? body, IValidator<ReopenPayrollMonthCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReopenPayrollMonthCommand { Id = id, Reason = reader.ReadString(Body(body), "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the allocations of the payment batches.</summary>
    /// <param name="id">The run.</param>
    /// <param name="body">The body, when one was sent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePayrollPaymentBatchesCommand> PaymentBatchesAsync(Guid id, JsonElement? body, IValidator<CreatePayrollPaymentBatchesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePayrollPaymentBatchesCommand
        {
            Id = id,
            Allocations = reader.ReadArray(Body(body), "allocations").Value?.Select((item, index) => new PayrollPaymentAllocation(
                reader.ReadGuid(item, "bank_account_id", Path(index, "bank_account_id")).Value,
                reader.ReadNullableGuidList(item, "employee_ids").Value,
                reader.ReadGuid(item, "department_id", Path(index, "department_id")).Value)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static JsonElement Body(JsonElement? sent) => sent is { ValueKind: JsonValueKind.Object } json ? json : EmptyObject;

    private static string Path(int index, string field) => string.Create(CultureInfo.InvariantCulture, $"allocations.{index}.{field}");
}
