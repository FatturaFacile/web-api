// <copyright file="EntryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>The rules of the form of a manual adjustment (Laravel "EntryRequest").</summary>
public static class EntryRules
{
    private const int MaxText = 255;
    private const int CurrencyLength = 3;
    private const decimal MaxPercentage = 100m;

    /// <summary>Checks the fields that need no database.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, PostEntryCommand body)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        _ = ContractRules.Filled(failures, "posting_date", body.PostingDate, Presence.Required);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, MaxText);
        ClmValidation.ExactLength(failures, "currency", body.Currency, Presence.Optional, CurrencyLength);
        if (!body.Lines.HasValue || body.Lines.Value is null)
        {
            ContractRules.Add(failures, "lines", "The lines field is required.");
            return;
        }

        if (body.Lines.Value.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field must have at least 1 items.");
        }

        for (var index = 0; index < body.Lines.Value.Count; index++)
        {
            CheckLine(failures, body.Lines.Value[index], "lines." + index.ToString(CultureInfo.InvariantCulture));
        }
    }

    /// <summary>Checks the centers the lines and their vectors are booked on.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="lookups">The database checks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, PostEntryCommand body, CenterLookups lookups, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(lookups);
        return CheckLookupsCoreAsync(failures, body, lookups, cancellationToken);
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, PostEntryCommand body, CenterLookups lookups, CancellationToken cancellationToken)
    {
        if (body.Lines.Value is not { } lines)
        {
            return;
        }

        var known = new Dictionary<Guid, bool>();
        for (var index = 0; index < lines.Count; index++)
        {
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
            await CheckCenterAsync(failures, key + ".cost_center_id", lines[index].CostCenterId, lookups, known, cancellationToken).ConfigureAwait(false);
            await CheckCenterAsync(failures, key + ".profit_center_id", lines[index].ProfitCenterId, lookups, known, cancellationToken).ConfigureAwait(false);
            await CheckProjectAsync(failures, key + ".project_id", lines[index].ProjectId, lookups, cancellationToken).ConfigureAwait(false);
            var vectors = lines[index].Vectors ?? [];
            for (var position = 0; position < vectors.Count; position++)
            {
                var vectorKey = key + ".vectors." + position.ToString(CultureInfo.InvariantCulture);
                await CheckCenterAsync(failures, vectorKey + ".cost_center_id", vectors[position].CostCenterId.Value, lookups, known, cancellationToken).ConfigureAwait(false);
                await CheckCenterAsync(failures, vectorKey + ".profit_center_id", vectors[position].ProfitCenterId.Value, lookups, known, cancellationToken).ConfigureAwait(false);
                await CheckProjectAsync(failures, vectorKey + ".project_id", vectors[position].ProjectId.Value, lookups, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static async Task CheckProjectAsync(ICollection<ValidationFailure> failures, string field, Guid? id, CenterLookups lookups, CancellationToken cancellationToken)
    {
        if (id is { } project && !await lookups.ProjectExistsAsync(project, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    private static async Task CheckCenterAsync(ICollection<ValidationFailure> failures, string field, Guid? id, CenterLookups lookups, Dictionary<Guid, bool> known, CancellationToken cancellationToken)
    {
        if (id is not { } center)
        {
            return;
        }

        if (!known.TryGetValue(center, out var exists))
        {
            exists = await lookups.ExistsAsync(center, cancellationToken).ConfigureAwait(false);
            known[center] = exists;
        }

        if (!exists)
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    private static void CheckLine(ICollection<ValidationFailure> failures, EntryLineInput line, string key)
    {
        _ = ContractRules.Filled(failures, key + ".amount", new Optional<decimal?>(line.Amount), Presence.Required);
        ContractRules.OneOf(failures, key + ".cost_element_type", new Optional<string?>(line.CostElementType), Presence.Optional, AnalyticalContract.CostElementTypes);
        ContractRules.Text(failures, key + ".description", new Optional<string?>(line.Description), Presence.Optional, MaxText);
        if (line.Vectors is not { } vectors)
        {
            return;
        }

        if (vectors.Count == 0)
        {
            ContractRules.Add(failures, key + ".vectors", $"The {ContractRules.Label(key)}.vectors field must have at least 1 items.");
        }

        for (var index = 0; index < vectors.Count; index++)
        {
            var vectorKey = key + ".vectors." + index.ToString(CultureInfo.InvariantCulture);
            ContractRules.OneOf(failures, vectorKey + ".cost_element_type", vectors[index].CostElementType, Presence.Optional, AnalyticalContract.CostElementTypes);
            ContractRules.Amount(failures, vectorKey + ".percentage", new Optional<decimal?>(vectors[index].Percentage), Presence.Optional, 0m, MaxPercentage, minExclusive: true);
        }
    }
}
