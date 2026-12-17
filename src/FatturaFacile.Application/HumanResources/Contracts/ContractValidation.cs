// <copyright file="ContractValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>The input rules of contracts and salary components.</summary>
public static class ContractValidation
{
    private const decimal MaxAmount = 999_999_999m;

    private static readonly string[] ContractTypes = ["permanent", "fixed_term", "apprenticeship", "contractor", "internship", "seasonal"];

    private static readonly string[] EmploymentTypes = ["full_time", "part_time", "contractor", "apprentice", "seasonal"];

    private static readonly string[] Units = ["months", "weeks", "days"];

    private static readonly string[] Bases = ["co_335c", "ccnl", "contract", "other"];

    private static readonly string[] Frequencies = ["monthly", "annual"];

    /// <summary>Checks a new contract with its salary components.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="command">The command.</param>
    public static void Check(ICollection<ValidationFailure> failures, CreateContractCommand command)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.Text(failures, "contract_number", command.ContractNumber, Presence.Optional, 60);
        ContractRules.OneOf(failures, "contract_type", command.ContractType, Presence.Required, ContractTypes);
        ContractRules.OneOf(failures, "employment_type", command.EmploymentType, Presence.Optional, EmploymentTypes);
        ContractRules.Text(failures, "job_title", command.JobTitle, Presence.Required, 150);
        _ = ContractRules.Filled(failures, "start_date", command.StartDate, Presence.Required);
        Money(failures, "weekly_hours", command.WeeklyHours, Presence.Required, 0m, 80m, minExclusive: true);
        Money(failures, "fte_percentage", command.FtePercentage, Presence.Optional, 0m, 100m, minExclusive: true);
        Money(failures, "base_annual_salary", command.BaseAnnualSalary, Presence.Required, 0m, MaxAmount);
        Money(failures, "hourly_rate", command.HourlyRate, Presence.Optional, 0m, MaxAmount);
        Money(failures, "loaded_hourly_cost", command.LoadedHourlyCost, Presence.Optional, 0m, MaxAmount);
        if (command.Currency.Or(fallback: null) is { } currency && currency.Length != 3)
        {
            ContractRules.Add(failures, "currency", "The currency field must be 3 characters.");
        }

        Details(failures, command);
        NotBefore(failures, "end_date", command.EndDate.Or(fallback: null), command.StartDate.Or(fallback: null), "start date");
        NotBefore(failures, "probation_end_date", command.ProbationEndDate.Or(fallback: null), command.StartDate.Or(fallback: null), "start date");
        if (command.SalaryComponents.Count > 50)
        {
            ContractRules.Add(failures, "salary_components", "The salary components field must not have more than 50 items.");
        }

        for (var index = 0; index < command.SalaryComponents.Count; index++)
        {
            Component(failures, command.SalaryComponents[index], Presence.Required, string.Create(CultureInfo.InvariantCulture, $"salary_components.{index}."));
        }
    }

    /// <summary>Checks a change of the descriptive data.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="command">The command.</param>
    public static void Check(ICollection<ValidationFailure> failures, UpdateContractCommand command)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.Text(failures, "job_title", command.JobTitle, Presence.RequiredWhenSent, 150);
        Details(failures, command);
    }

    /// <summary>Checks a salary component.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="presence">Whether code, description and amount must be sent.</param>
    /// <param name="prefix">The prefix of the error keys.</param>
    public static void Component(ICollection<ValidationFailure> failures, SalaryComponentFields fields, Presence presence, string prefix = "")
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, prefix + "wage_type_code", fields.WageTypeCode, presence, 20);
        ContractRules.Text(failures, prefix + "description", fields.Description, presence, 150);
        Money(failures, prefix + "amount", fields.Amount, presence, -MaxAmount, MaxAmount);
        ContractRules.OneOf(failures, prefix + "frequency", fields.Frequency, Presence.Optional, Frequencies);
        NotBefore(failures, prefix + "valid_to", fields.ValidTo.Or(fallback: null), fields.ValidFrom.Or(fallback: null), "valid from");
    }

    /// <summary>Refuses a date that precedes the day a period starts.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The date.</param>
    /// <param name="start">The start.</param>
    /// <param name="startLabel">The words naming the start.</param>
    public static void NotBefore(ICollection<ValidationFailure> failures, string field, DateOnly? value, DateOnly? start, string startLabel)
    {
        if (value < start)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a date after or equal to {startLabel}.");
        }
    }

    private static void Money(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, Presence presence, decimal min, decimal max, bool minExclusive = false)
    {
        ContractRules.Amount(failures, field, value, presence, min, max, minExclusive);
        if (value.Or(fallback: null) is { } number && decimal.Round(number, 2, MidpointRounding.AwayFromZero) != number)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must have 0-2 decimal places.");
        }
    }

    private static void Details(ICollection<ValidationFailure> failures, ContractNoticeFields fields)
    {
        ContractRules.Text(failures, "collective_agreement", fields.CollectiveAgreement, Presence.Optional, 120);
        ContractRules.Text(failures, "level_code", fields.LevelCode, Presence.Optional, 40);
        ContractRules.Text(failures, "notes", fields.Notes, Presence.Optional, 5000);
        if (fields.Terms.Or(fallback: null) is { } terms && terms.ValueKind != JsonValueKind.Null && terms.GetRawText().Length > 8000)
        {
            ContractRules.Add(failures, "terms", "The terms field is invalid.");
        }

        // The collective agreement tables are not part of this database yet, so no identifier can name one.
        if (fields.CollectiveAgreementId.Or(fallback: null) is not null)
        {
            ContractRules.Add(failures, "collective_agreement_id", "The selected collective agreement id is invalid.");
        }

        if (fields.CollectiveAgreementLevelId.Or(fallback: null) is not null)
        {
            ContractRules.Add(failures, "collective_agreement_level_id", "The selected collective agreement level id is invalid.");
        }

        Notice(failures, "notice_period", fields.NoticePeriodValue, fields.NoticePeriodUnit);
        Notice(failures, "notice_period_employer", fields.NoticePeriodEmployerValue, fields.NoticePeriodEmployerUnit);
        Notice(failures, "notice_period_employee", fields.NoticePeriodEmployeeValue, fields.NoticePeriodEmployeeUnit);
        ContractRules.OneOf(failures, "notice_period_basis", fields.NoticePeriodBasis, Presence.Optional, Bases);
        if (fields.InstallmentsPerYear.Or(fallback: null) is < 12 or > 15)
        {
            ContractRules.Add(failures, "installments_per_year", "The selected installments per year is invalid.");
        }
    }

    private static void Notice(ICollection<ValidationFailure> failures, string prefix, Optional<int?> value, Optional<string?> unit)
    {
        var valueField = prefix + "_value";
        var unitField = prefix + "_unit";
        var length = value.Or(fallback: null);
        var kind = unit.Or(fallback: null);
        if (length is < 0 or > 60)
        {
            ContractRules.Add(failures, valueField, $"The {ContractRules.Label(valueField)} field must be between 0 and 60.");
        }

        ContractRules.OneOf(failures, unitField, unit, Presence.Optional, Units);
        if (length is null && kind is not null)
        {
            ContractRules.Add(failures, valueField, $"The {ContractRules.Label(valueField)} field is required.");
        }

        if (kind is null && length is not null)
        {
            ContractRules.Add(failures, unitField, $"The {ContractRules.Label(unitField)} field is required.");
        }
    }
}
