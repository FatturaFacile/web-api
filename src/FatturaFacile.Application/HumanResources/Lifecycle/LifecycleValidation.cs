// <copyright file="LifecycleValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>The input rules shared by the lifecycle commands.</summary>
/// <param name="references">The reference rules.</param>
public sealed class LifecycleValidation(HrReferences references)
{
    /// <summary>The highest accepted salary.</summary>
    public const decimal MaxSalary = 999_999_999m;

    /// <summary>Checks the reason of a status period.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="value">The reason.</param>
    /// <param name="presence">Whether it must be sent.</param>
    public static void Reason(ICollection<ValidationFailure> failures, Optional<string?> value, Presence presence)
    {
        ContractRules.Text(failures, "reason", value, presence, 255);
        if (value.Or(fallback: null) is { Length: < 3 })
        {
            ContractRules.Add(failures, "reason", "The reason field must be at least 3 characters.");
        }
    }

    /// <summary>Checks the references of a promotion.</summary>
    /// <param name="command">The command.</param>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(PromoteEmployeeCommand command, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return CheckPromotionAsync(command, failures, cancellationToken);
    }

    /// <summary>Checks the references of a transfer.</summary>
    /// <param name="command">The command.</param>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(TransferEmployeeCommand command, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return CheckTransferAsync(command, failures, cancellationToken);
    }

    private async Task CheckPromotionAsync(PromoteEmployeeCommand command, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        await references.PositionAsync(failures, "new_position_id", command.NewPositionId, cancellationToken).ConfigureAwait(false);
        await references.JobGradeAsync(failures, "new_job_grade_id", command.NewJobGradeId, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckTransferAsync(TransferEmployeeCommand command, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        await references.DepartmentAsync(failures, "to_department_id", command.ToDepartmentId, cancellationToken).ConfigureAwait(false);
        await references.TeamAsync(failures, "to_team_id", command.ToTeamId, cancellationToken).ConfigureAwait(false);
        await references.BusinessUnitAsync(failures, "to_business_unit_id", command.ToBusinessUnitId, cancellationToken).ConfigureAwait(false);
        await references.CostCenterAsync(failures, "to_cost_center_id", command.ToCostCenterId, cancellationToken).ConfigureAwait(false);
        await references.PositionAsync(failures, "to_position_id", command.ToPositionId, cancellationToken).ConfigureAwait(false);
        await references.EmployeeAsync(failures, "to_manager_id", command.ToManagerId, cancellationToken).ConfigureAwait(false);
    }
}
