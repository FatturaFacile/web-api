// <copyright file="CostCenterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Controlling;
using FluentValidation.Results;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>The rules of the cost center form (Laravel "CostCenterRequest") and the copy of its fields to a cost center.</summary>
public static class CostCenterRules
{
    private const int CodeLength = 40;
    private const int NameLength = 160;

    /// <summary>Checks the fields that need no database.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, CostCenterFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "code", body.Code, Presence.Required, CodeLength);
        ContractRules.Text(failures, "name", body.Name, Presence.Required, NameLength);
        ContractRules.OneOf(failures, "center_type", body.CenterType, Presence.Required, ControllingContract.CenterTypes);
        ClmValidation.NotBefore(failures, "valid_to", body.ValidTo.Value, body.ValidFrom.Value, "valid_from");
    }

    /// <summary>Checks the fields that point at other rows.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="selfId">The cost center being changed, null for a creation.</param>
    /// <param name="lookups">The database checks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, CostCenterFields body, Guid? selfId, ControllingLookups lookups, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(lookups);
        return CheckLookupsCoreAsync(failures, body, selfId, lookups, cancellationToken);
    }

    /// <summary>Copies the fields that were sent to a cost center.</summary>
    /// <param name="center">The cost center.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(ControllingCostCenter center, CostCenterFields body)
    {
        ArgumentNullException.ThrowIfNull(center);
        ArgumentNullException.ThrowIfNull(body);
        center.Code = body.Code.Value!;
        center.Name = body.Name.Value!;
        center.CenterType = body.CenterType.Value!;
        center.IsActive = body.IsActive.Value ?? center.IsActive;
        if (body.ParentId.HasValue)
        {
            center.ParentId = body.ParentId.Value;
        }

        if (body.ResponsibleUserId.HasValue)
        {
            center.ResponsibleUserId = body.ResponsibleUserId.Value;
        }

        if (body.ValidFrom.HasValue)
        {
            center.ValidFrom = body.ValidFrom.Value;
        }

        if (body.ValidTo.HasValue)
        {
            center.ValidTo = body.ValidTo.Value;
        }
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, CostCenterFields body, Guid? selfId, ControllingLookups lookups, CancellationToken cancellationToken)
    {
        if (body.ParentId.Value is { } parent && (parent == selfId || !await lookups.CenterExistsAsync(parent, cancellationToken).ConfigureAwait(false)))
        {
            ContractRules.Add(failures, "parent_id", "The selected parent id is invalid.");
        }

        if (!string.IsNullOrEmpty(body.Code.Value) && body.Code.Value.Length <= CodeLength && await lookups.CenterCodeTakenAsync(body.Code.Value, selfId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }
    }
}
