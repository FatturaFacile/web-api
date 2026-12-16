// <copyright file="JobRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Controlling;
using FluentValidation.Results;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>The rules of the job form (Laravel "JobRequest") and the copy of its fields to a job.</summary>
public static class JobRules
{
    private const int CodeLength = 40;
    private const int NameLength = 160;

    /// <summary>Checks the fields that need no database.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, JobFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "code", body.Code, Presence.Required, CodeLength);
        ContractRules.Text(failures, "name", body.Name, Presence.Required, NameLength);
        ContractRules.OneOf(failures, "status", body.Status, Presence.Required, ControllingContract.JobStatuses);
        ClmValidation.NotBefore(failures, "end_date", body.EndDate.Value, body.StartDate.Value, "start_date");
        ContractRules.Amount(failures, "contract_value", body.ContractValue, Presence.Optional, 0m, max: null);
        ContractRules.Amount(failures, "estimated_cost_budget", body.EstimatedCostBudget, Presence.Optional, 0m, max: null);
    }

    /// <summary>Checks the fields that point at other rows.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="selfId">The job being changed, null for a creation.</param>
    /// <param name="lookups">The database checks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, JobFields body, Guid? selfId, ControllingLookups lookups, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(lookups);
        return CheckLookupsCoreAsync(failures, body, selfId, lookups, cancellationToken);
    }

    /// <summary>Copies the fields that were sent to a job.</summary>
    /// <param name="job">The job.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(ControllingJob job, JobFields body)
    {
        ArgumentNullException.ThrowIfNull(job);
        ArgumentNullException.ThrowIfNull(body);
        job.Code = body.Code.Value!;
        job.Name = body.Name.Value!;
        job.Status = body.Status.Value!;
        if (body.CustomerId.HasValue)
        {
            job.CustomerId = body.CustomerId.Value;
        }

        if (body.SalesOrderId.HasValue)
        {
            job.SalesOrderId = body.SalesOrderId.Value;
        }

        if (body.CostCenterId.HasValue)
        {
            job.CostCenterId = body.CostCenterId.Value;
        }

        if (body.StartDate.HasValue)
        {
            job.StartDate = body.StartDate.Value;
        }

        if (body.EndDate.HasValue)
        {
            job.EndDate = body.EndDate.Value;
        }

        if (body.ContractValue.HasValue)
        {
            job.ContractValue = body.ContractValue.Value ?? 0m;
        }

        if (body.EstimatedCostBudget.HasValue)
        {
            job.EstimatedCostBudget = body.EstimatedCostBudget.Value ?? 0m;
        }
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, JobFields body, Guid? selfId, ControllingLookups lookups, CancellationToken cancellationToken)
    {
        if (body.CustomerId.Value is { } customer && !await lookups.ContactExistsAsync(customer, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "customer_id", "The selected customer id is invalid.");
        }

        if (body.CostCenterId.Value is { } center && !await lookups.CenterExistsAsync(center, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "cost_center_id", "The selected cost center id is invalid.");
        }

        if (!string.IsNullOrEmpty(body.Code.Value) && body.Code.Value.Length <= CodeLength && await lookups.JobCodeTakenAsync(body.Code.Value, selfId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }
    }
}
