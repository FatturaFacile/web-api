// <copyright file="OrganizationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>The rules of the department and position commands.</summary>
/// <param name="references">The reference checks.</param>
public sealed class OrganizationRules(HrReferences references)
{
    private const int MaxHeadcount = 100_000;

    /// <summary>Checks the values of a department.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="fields">The values.</param>
    /// <param name="creating">Whether the department is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, DepartmentFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", fields.Code, presence, 60);
        ContractRules.Text(failures, "name", fields.Name, presence, 150);
    }

    /// <summary>Checks the values of a position.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="fields">The values.</param>
    /// <param name="creating">Whether the position is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, PositionFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", fields.Code, presence, 60);
        ContractRules.Text(failures, "title", fields.Title, presence, 150);
        if (fields.HeadcountBudget.Or(fallback: null) is < 0 or > MaxHeadcount)
        {
            ContractRules.Add(failures, "headcount_budget", "The headcount budget field must be between 0 and 100000.");
        }
    }

    /// <summary>Checks that the references of a department exist in the tenant.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="fields">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, DepartmentFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        return CheckCoreAsync(failures, fields, cancellationToken);
    }

    /// <summary>Checks that the references of a position exist in the tenant.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="fields">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, PositionFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        return CheckCoreAsync(failures, fields, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, DepartmentFields fields, CancellationToken cancellationToken)
    {
        await references.DepartmentAsync(failures, "parent_id", fields.ParentId, cancellationToken).ConfigureAwait(false);
        await references.BusinessUnitAsync(failures, "business_unit_id", fields.BusinessUnitId, cancellationToken).ConfigureAwait(false);
        await references.CostCenterAsync(failures, "cost_center_id", fields.CostCenterId, cancellationToken).ConfigureAwait(false);
        await references.EmployeeAsync(failures, "manager_employee_id", fields.ManagerEmployeeId, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, PositionFields fields, CancellationToken cancellationToken)
    {
        await references.DepartmentAsync(failures, "department_id", fields.DepartmentId, cancellationToken).ConfigureAwait(false);
        await references.JobGradeAsync(failures, "job_grade_id", fields.JobGradeId, cancellationToken).ConfigureAwait(false);
        await references.PositionAsync(failures, "reports_to_position_id", fields.ReportsToPositionId, cancellationToken).ConfigureAwait(false);
    }
}
