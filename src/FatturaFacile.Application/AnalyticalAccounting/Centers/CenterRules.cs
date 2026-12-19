// <copyright file="CenterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FluentValidation.Results;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>The rules of a center form (Laravel "CenterRequest") and the copy of its fields to a center.</summary>
public static class CenterRules
{
    private const int CodeLength = 40;
    private const int NameLength = 160;

    /// <summary>Checks the fields that need no database.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">Required for a creation, required when sent for a change.</param>
    public static void Check(ICollection<ValidationFailure> failures, CenterFields body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "code", body.Code, presence, CodeLength);
        ContractRules.Text(failures, "name", body.Name, presence, NameLength);
        ContractRules.OneOf(failures, "center_type", body.CenterType, presence, AnalyticalContract.CenterTypes);
        ContractRules.OneOf(failures, "category", body.Category, presence, AnalyticalContract.CenterCategories);
        ContractRules.Text(failures, "manager_name", body.ManagerName, Presence.Optional, NameLength);
        ClmValidation.NotBefore(failures, "valid_to", body.ValidTo.Value, body.ValidFrom.Value, "valid_from");
        ContractRules.OneOf(failures, "default_cost_element_type", body.DefaultCostElementType, Presence.Optional, AnalyticalContract.CostElementTypes);
        if (body.NameTranslations.Value is { } names)
        {
            foreach (var (locale, name) in names)
            {
                var key = "name_translations." + locale;
                if (name is null)
                {
                    ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field must be a string.");
                }
                else if (name.Length > NameLength)
                {
                    ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field must not be greater than {NameLength} characters.");
                }
            }
        }
    }

    /// <summary>Checks the fields that point at other rows.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="selfId">The center being changed, null for a creation.</param>
    /// <param name="lookups">The database checks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, CenterFields body, Guid? selfId, CenterLookups lookups, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(lookups);
        return CheckLookupsCoreAsync(failures, body, selfId, lookups, cancellationToken);
    }

    /// <summary>Copies the fields that were sent to a center.</summary>
    /// <param name="center">The center.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(AnalyticalCenter center, CenterFields body)
    {
        ArgumentNullException.ThrowIfNull(center);
        ArgumentNullException.ThrowIfNull(body);
        if (body.ParentId.HasValue)
        {
            center.ParentId = body.ParentId.Value;
        }

        if (body.Code.HasValue)
        {
            center.Code = body.Code.Value!;
        }

        if (body.Name.HasValue)
        {
            center.Name = body.Name.Value!;
        }

        if (body.NameTranslations.HasValue)
        {
            center.NameTranslationsJson = AnalyticalJson.WriteNames(body.NameTranslations.Value);
        }

        if (body.CenterType.HasValue)
        {
            center.CenterType = body.CenterType.Value!;
        }

        if (body.Category.HasValue)
        {
            center.Category = body.Category.Value!;
        }

        if (body.ManagerUserId.HasValue)
        {
            center.ManagerUserId = body.ManagerUserId.Value;
        }

        if (body.ManagerName.HasValue)
        {
            center.ManagerName = body.ManagerName.Value;
        }

        center.IsActive = body.IsActive.Value ?? center.IsActive;
        ApplyDefaults(center, body);
        if (body.ValidFrom.HasValue)
        {
            center.ValidFrom = body.ValidFrom.Value;
        }

        if (body.ValidTo.HasValue)
        {
            center.ValidTo = body.ValidTo.Value;
        }
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, CenterFields body, Guid? selfId, CenterLookups lookups, CancellationToken cancellationToken)
    {
        if (body.Code.Value is { Length: > 0 and <= CodeLength } code && await lookups.CodeTakenAsync(code, selfId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }

        if (body.ParentId.Value is { } parent && (parent == selfId || !await lookups.ExistsAsync(parent, cancellationToken).ConfigureAwait(false)))
        {
            ContractRules.Add(failures, "parent_id", "The selected parent id is invalid.");
        }

        if (body.DefaultProfitCenterId.Value is { } profit && !await lookups.ExistsAsync(profit, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "default_profit_center_id", "The selected default profit center id is invalid.");
        }

        if (body.DefaultProjectId.Value is { } project && !await lookups.ProjectExistsAsync(project, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "default_project_id", "The selected default project id is invalid.");
        }
    }

    private static void ApplyDefaults(AnalyticalCenter center, CenterFields body)
    {
        if (body.DefaultProfitCenterId.HasValue)
        {
            center.DefaultProfitCenterId = body.DefaultProfitCenterId.Value;
        }

        if (body.DefaultProjectId.HasValue)
        {
            center.DefaultProjectId = body.DefaultProjectId.Value;
        }

        if (body.DefaultProductLineId.HasValue)
        {
            center.DefaultProductLineId = body.DefaultProductLineId.Value;
        }

        if (body.DefaultCostElementType.HasValue)
        {
            center.DefaultCostElementType = body.DefaultCostElementType.Value;
        }

        if (body.Metadata.HasValue)
        {
            center.MetadataJson = AnalyticalJson.WriteMetadata(body.Metadata.Value);
        }
    }
}
