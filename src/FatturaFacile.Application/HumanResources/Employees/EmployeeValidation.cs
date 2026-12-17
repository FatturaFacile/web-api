// <copyright file="EmployeeValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Mail;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>The rules of the employee commands.</summary>
/// <param name="references">The reference checks.</param>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class EmployeeValidation(HrReferences references, IRepository<TenantMembership> memberships, ITenantProvider tenant)
{
    private const decimal MaxSalary = 999_999_999m;

    private static readonly string[] EmploymentTypes = ["full_time", "part_time", "contractor", "apprentice", "seasonal"];

    private static readonly string[] ContractTypes = ["permanent", "fixed_term", "apprenticeship", "contractor", "internship"];

    /// <summary>Checks the values of a hiring.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="command">The command.</param>
    public static void Check(ICollection<ValidationFailure> failures, HireEmployeeCommand command)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.Text(failures, "first_name", command.FirstName, Presence.Required, 100);
        ContractRules.Text(failures, "last_name", command.LastName, Presence.Required, 100);
        ContractRules.Text(failures, "work_email", command.WorkEmail, Presence.Required, 180);
        Email(failures, "work_email", command.WorkEmail.Or(fallback: null));
        ContractRules.Amount(failures, "base_annual_salary", command.BaseAnnualSalary, Presence.Required, 0m, MaxSalary);
        ContractRules.Text(failures, "employee_number", command.EmployeeNumber, Presence.Optional, 60);
        ContractRules.OneOf(failures, "employment_type", command.EmploymentType, Presence.Optional, EmploymentTypes);
        ContractRules.OneOf(failures, "contract_type", command.ContractType, Presence.Optional, ContractTypes);
        ContractRules.Amount(failures, "weekly_hours", command.WeeklyHours, Presence.Optional, 1m, 60m);
        if (command.ProbationMonths.Or(fallback: null) is < 0 or > 12)
        {
            ContractRules.Add(failures, "probation_months", "The probation months field must be between 0 and 12.");
        }
    }

    /// <summary>Checks the values of a change of personal data.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="command">The command.</param>
    public static void Check(ICollection<ValidationFailure> failures, UpdateEmployeeCommand command)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.Text(failures, "first_name", command.FirstName, Presence.RequiredWhenSent, 100);
        ContractRules.Text(failures, "last_name", command.LastName, Presence.RequiredWhenSent, 100);
        ContractRules.Text(failures, "phone", command.Phone, Presence.Optional, 50);
        ContractRules.Text(failures, "personal_email", command.PersonalEmail, Presence.Optional, 180);
        Email(failures, "personal_email", command.PersonalEmail.Or(fallback: null));
        Json(failures, "emergency_contact", command.EmergencyContact.Or(fallback: null), 4000);
        Json(failures, "metadata", command.Metadata.Or(fallback: null), 8000);
    }

    /// <summary>Checks that the references of a hiring exist in the tenant.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, HireEmployeeCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        return CheckReferencesCoreAsync(failures, command, cancellationToken);
    }

    private static void Email(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value) && !(MailAddress.TryCreate(value, out var address) && string.Equals(address.Address, value, StringComparison.Ordinal)))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid email address.");
        }
    }

    private static void Json(ICollection<ValidationFailure> failures, string field, JsonElement? value, int maxLength)
    {
        if (value is not { } element || element.ValueKind == JsonValueKind.Null)
        {
            return;
        }

        if (element.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array) || element.GetRawText().Length > maxLength)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is invalid.");
        }
    }

    private async Task CheckReferencesCoreAsync(ICollection<ValidationFailure> failures, HireEmployeeCommand command, CancellationToken cancellationToken)
    {
        await references.DepartmentAsync(failures, "department_id", command.DepartmentId, cancellationToken).ConfigureAwait(false);
        await references.TeamAsync(failures, "team_id", command.TeamId, cancellationToken).ConfigureAwait(false);
        await references.BusinessUnitAsync(failures, "business_unit_id", command.BusinessUnitId, cancellationToken).ConfigureAwait(false);
        await references.CostCenterAsync(failures, "cost_center_id", command.CostCenterId, cancellationToken).ConfigureAwait(false);
        await references.PositionAsync(failures, "position_id", command.PositionId, cancellationToken).ConfigureAwait(false);
        await references.JobGradeAsync(failures, "job_grade_id", command.JobGradeId, cancellationToken).ConfigureAwait(false);
        await references.EmployeeAsync(failures, "manager_id", command.ManagerId, cancellationToken).ConfigureAwait(false);
        if (command.UserId.Or(fallback: null) is { } user)
        {
            var tenantId = tenant.TenantId;
            if (!await memberships.AnyAsync(x => x.TenantId == tenantId && x.UserId == user, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "user_id", "The selected user id is invalid.");
            }
        }
    }
}
