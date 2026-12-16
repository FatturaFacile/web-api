// <copyright file="RollupVersionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ManufacturingCosting;
using FluentValidation.Results;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>The rules of the version forms.</summary>
public static class RollupVersionRules
{
    /// <summary>Checks the shape of the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, RollupVersionFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "name", body.Name, Presence.Required, 160);
        ClmValidation.Whole(failures, "fiscal_year", body.FiscalYear, Presence.Required, 2000, 2100);
        _ = ContractRules.Filled(failures, "effective_from", body.EffectiveFrom, Presence.Required);
        ClmValidation.NotBefore(failures, "effective_to", body.EffectiveTo.Value, body.EffectiveFrom.Value, "effective_from");
        ContractRules.OneOf(failures, "valuation_standard", body.ValuationStandard, Presence.Required, CostingContract.ValuationStandards);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 2000);
        ClmValidation.Uuids(failures, "item_ids", body.ItemIds);
        if (body.ItemIds.Value is { Count: > 500 })
        {
            ContractRules.Add(failures, "item_ids", "The item ids field must not have more than 500 items.");
        }
    }

    /// <summary>Checks that the chosen items exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="source">The production structure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task CheckItemsAsync(ICollection<ValidationFailure> failures, RollupVersionFields body, IProductionStructureSource source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(source);
        return CheckItemsCoreAsync(failures, body.ItemIds.Value ?? [], source, cancellationToken);
    }

    /// <summary>Writes the fields on the version.</summary>
    /// <param name="version">The version.</param>
    /// <param name="body">The validated fields.</param>
    public static void Apply(StandardCostRollupVersion version, RollupVersionFields body)
    {
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(body);
        version.Name = body.Name.Value!;
        version.FiscalYear = body.FiscalYear.Value!.Value;
        version.EffectiveFrom = body.EffectiveFrom.Value!.Value;
        version.EffectiveTo = body.EffectiveTo.Value;
        version.ValuationStandard = body.ValuationStandard.Value!;
        version.Notes = body.Notes.Value;
    }

    private static async Task CheckItemsCoreAsync(ICollection<ValidationFailure> failures, IReadOnlyList<string> ids, IProductionStructureSource source, CancellationToken cancellationToken)
    {
        if (ids.Count > 500)
        {
            return;
        }

        for (var index = 0; index < ids.Count; index++)
        {
            if (Guid.TryParse(ids[index], out var id) && await source.FindItemAsync(id, cancellationToken).ConfigureAwait(false) is null)
            {
                var key = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"item_ids.{index}");
                ContractRules.Add(failures, key, $"The selected {ContractRules.Label(key)} is invalid.");
            }
        }
    }
}
