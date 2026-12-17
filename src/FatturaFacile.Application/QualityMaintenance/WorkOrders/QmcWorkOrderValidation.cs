// <copyright file="QmcWorkOrderValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>The rules shared by the opening and the change of a work order.</summary>
/// <param name="assets">The assets.</param>
/// <param name="plans">The maintenance plans.</param>
/// <param name="nonconformities">The non-conformities.</param>
/// <param name="rules">The condition rules.</param>
/// <param name="memberships">The memberships of the company.</param>
/// <param name="tenants">The tenant of the request.</param>
public sealed class QmcWorkOrderValidation(
    IRepository<ManagedAsset> assets,
    IRepository<MaintenancePlan> plans,
    IRepository<QualityNonconformity> nonconformities,
    IRepository<QmcConditionRule> rules,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants)
{
    private const int TitleLimit = 200;
    private const int TextLimit = 5000;
    private const int TaskTitleLimit = 250;
    private const int TaskNotesLimit = 2000;
    private const int TaskLimit = 200;
    private const int TechnicianLimit = 20;
    private const decimal MaxMoney = 999_999_999_999m;

    /// <summary>Checks the shape of the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, QmcWorkOrderFields fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "title", fields.Title, Presence.Optional, TitleLimit);
        ContractRules.OneOf(failures, "priority", fields.Priority, Presence.Optional, MaintenanceLookups.Priorities);
        ContractRules.Text(failures, "problem_description", fields.ProblemDescription, Presence.Optional, TextLimit);
        ContractRules.Text(failures, "symptom", fields.Symptom, Presence.Optional, TextLimit);
        ContractRules.Text(failures, "cause", fields.Cause, Presence.Optional, TextLimit);
        ContractRules.Text(failures, "remedy", fields.Remedy, Presence.Optional, TextLimit);
        ContractRules.Text(failures, "failure_code", fields.FailureCode, Presence.Optional, 60);
        AssetRules.DecimalPlaces(failures, "estimated_cost", fields.EstimatedCost, 2, 0m, MaxMoney);
        CheckTasks(failures, fields.Tasks.Value);
        CheckTechnicians(failures, fields.TechnicianIds.Value);
    }

    /// <summary>Checks the records referred to.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, QmcWorkOrderFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        return CheckReferencesCoreAsync(failures, fields, cancellationToken);
    }

    private static void CheckTasks(ICollection<ValidationFailure> failures, IReadOnlyList<QmcWorkOrderTaskInput>? tasks)
    {
        if (tasks is null)
        {
            return;
        }

        if (tasks.Count > TaskLimit)
        {
            ContractRules.Add(failures, "tasks", "The tasks field must not have more than 200 items.");
        }
        else if (tasks.Any(x => string.IsNullOrWhiteSpace(x.Title) || x.Title.Length > TaskTitleLimit || x.Notes?.Length > TaskNotesLimit))
        {
            ContractRules.Add(failures, "tasks", "Every task needs a title of at most 250 characters and notes of at most 2000.");
        }
    }

    private static void CheckTechnicians(ICollection<ValidationFailure> failures, IReadOnlyList<string>? ids)
    {
        if (ids is not null && (ids.Count > TechnicianLimit || ids.Any(x => !Guid.TryParse(x, out _)) || ids.ToHashSet(StringComparer.OrdinalIgnoreCase).Count != ids.Count))
        {
            ContractRules.Add(failures, "technician_ids", "The technician ids must be at most 20 different identifiers.");
        }
    }

    private async Task CheckReferencesCoreAsync(ICollection<ValidationFailure> failures, QmcWorkOrderFields fields, CancellationToken cancellationToken)
    {
        if (fields.AssetId.Value is { } asset && !await assets.AnyAsync(x => x.Id == asset, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "asset_id", "The selected asset id is invalid.");
        }

        // A plan of another asset would be moved to its next date by the completion of this order.
        if (fields.PlanId.Value is { } plan
            && !await plans.AnyAsync(x => x.Id == plan && (x.AssetId == null || x.AssetId == fields.AssetId.Value), cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "plan_id", "The selected plan id is invalid.");
        }

        if (fields.NcrId.Value is { } ncr && !await nonconformities.AnyAsync(x => x.Id == ncr, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "ncr_id", "The selected ncr id is invalid.");
        }

        if (fields.ConditionRuleId.Value is { } rule && !await rules.AnyAsync(x => x.Id == rule, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "condition_rule_id", "The selected condition rule id is invalid.");
        }

        if (fields.AssignedTechnicianId.Value is { } assigned && !await IsMemberAsync(assigned, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "assigned_technician_id", "The selected assigned technician id is invalid.");
        }

        foreach (var value in fields.TechnicianIds.Value ?? [])
        {
            if (Guid.TryParse(value, out var user) && !await IsMemberAsync(user, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "technician_ids", "The selected technician id is invalid.");
                return;
            }
        }
    }

    private async Task<bool> IsMemberAsync(Guid userId, CancellationToken cancellationToken) =>
        tenants.TenantId is { } tenantId && await memberships.AnyAsync(x => x.TenantId == tenantId && x.UserId == userId, cancellationToken).ConfigureAwait(false);
}
