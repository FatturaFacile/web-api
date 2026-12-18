// <copyright file="HrTimeBankPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.HumanResources.Reconciliation;
using FatturaFacile.Application.HumanResources.TimeBank;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the request bodies of the time bank, the payroll reconciliation and the onboarding templates.</summary>
public static class HrTimeBankPayload
{
    /// <summary>Reads the body of <see cref="AdjustTimeBankCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AdjustTimeBankCommand> AdjustAsync(JsonElement body, IValidator<AdjustTimeBankCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AdjustTimeBankCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            Minutes = reader.ReadInt(body, "minutes"),
            Date = reader.ReadDateOnly(body, "date"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="OpenTimeBankCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<OpenTimeBankCommand> OpenAsync(JsonElement body, IValidator<OpenTimeBankCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new OpenTimeBankCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            Minutes = reader.ReadInt(body, "minutes"),
            AsOf = reader.ReadDateOnly(body, "as_of"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ConvertOvertimeToTimeBankCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConvertOvertimeToTimeBankCommand> ConvertAsync(JsonElement body, IValidator<ConvertOvertimeToTimeBankCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConvertOvertimeToTimeBankCommand { EmployeeId = reader.ReadGuid(body, "employee_id"), Month = reader.ReadString(body, "month") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="TakeTimeBankTimeOffCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TakeTimeBankTimeOffCommand> TimeOffAsync(JsonElement body, IValidator<TakeTimeBankTimeOffCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TakeTimeBankTimeOffCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            Date = reader.ReadDateOnly(body, "date"),
            Minutes = reader.ReadInt(body, "minutes"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveTimeBankSettingsCommand"/>.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveTimeBankSettingsCommand> SettingsAsync(Guid employeeId, JsonElement body, IValidator<SaveTimeBankSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveTimeBankSettingsCommand
        {
            EmployeeId = employeeId,
            CapMinutes = reader.ReadInt(body, "cap_minutes"),
            ExpiryMonths = reader.ReadInt(body, "expiry_months"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="LockPayrollReconciliationCommand"/>, which may be empty.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="body">The request body, if any.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<LockPayrollReconciliationCommand> LockAsync(int year, int month, JsonElement? body, IValidator<LockPayrollReconciliationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var sent = body ?? default;
        var command = new LockPayrollReconciliationCommand
        {
            Year = year,
            Month = month,
            AcknowledgeBlockingAnomalies = reader.ReadBoolean(sent, "acknowledge_blocking_anomalies"),
            OverrideReason = reader.ReadString(sent, "override_reason"),
            TransferToPayroll = reader.ReadBoolean(sent, "transfer_to_payroll"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateOnboardingTemplateCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateOnboardingTemplateCommand> TemplateAsync(JsonElement body, IValidator<CreateOnboardingTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "tasks");
        var tasks = items.HasValue && items.Value is { } elements
            ? new Optional<IReadOnlyList<OnboardingTaskInput>?>([.. elements.Select((item, index) => TaskOf(reader, item, index))])
            : default;
        var command = new CreateOnboardingTemplateCommand { Name = reader.ReadString(body, "name"), Tasks = tasks };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static OnboardingTaskInput TaskOf(JsonFieldReader reader, JsonElement item, int index)
    {
        var path = string.Create(CultureInfo.InvariantCulture, $"tasks.{index}.");
        return new OnboardingTaskInput(reader.ReadString(item, "title", path + "title"), reader.ReadInt(item, "due_after_days", path + "due_after_days"));
    }
}
