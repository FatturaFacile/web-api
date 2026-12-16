// <copyright file="BudgetVersionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>The form rules and the domain rules of the budget versions.</summary>
public static class BudgetVersionRules
{
    private const int WeightDecimals = 6;

    /// <summary>Checks the form of a new or changed version.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether every mandatory field has to be sent.</param>
    public static void Check(ICollection<ValidationFailure> failures, BudgetVersionFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "name", body.Name, required, 160);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 2000);
        ClmValidation.Whole(failures, "fiscal_year", body.FiscalYear, required, 2000, 2100);
        ContractRules.OneOf(failures, "version_type", body.VersionType, required, BudgetVersionTypes.All);
        var scenario = string.Equals(body.VersionType.Value, BudgetVersionTypes.Scenario, StringComparison.Ordinal) && (creating || body.ScenarioKind.HasValue);
        ContractRules.OneOf(failures, "scenario_kind", body.ScenarioKind, scenario ? Presence.Required : Presence.Optional, BudgetScenarioKinds.All);
        ContractRules.OneOf(failures, "granularity", body.Granularity, Presence.Optional, BudgetGranularities.All);
        ClmValidation.ExactLength(failures, "currency", body.Currency, required, 3);
        CheckWeights(failures, body.SeasonalWeights.Value);
    }

    /// <summary>Normalizes the seasonal weights and refuses a set that cannot allocate anything.</summary>
    /// <param name="values">The weights.</param>
    /// <returns>The weights with six decimals.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The weights cannot allocate anything.</exception>
    public static IReadOnlyList<decimal> Weights(IReadOnlyList<decimal>? values)
    {
        if (values is not { Count: 12 })
        {
            throw BudgetErrors.WeightsCount();
        }

        decimal[] clean = [.. values.Select(w => Math.Round(w, WeightDecimals, MidpointRounding.ToZero))];
        return clean.Any(w => w < 0m) || clean.Sum() <= 0m ? throw BudgetErrors.WeightsInvalid("seasonal_weights") : clean;
    }

    /// <summary>Copies the sent fields on a version.</summary>
    /// <param name="version">The version.</param>
    /// <param name="body">The fields.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The seasonal weights cannot allocate anything.</exception>
    public static void Apply(BudgetVersion version, BudgetVersionFields body)
    {
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(body);
        version.Name = body.Name.Value ?? version.Name;
        version.Description = body.Description.HasValue ? body.Description.Value : version.Description;
        version.FiscalYear = body.FiscalYear.Value ?? version.FiscalYear;
        version.YearStart = body.YearStart.Value ?? version.YearStart;
        version.Granularity = body.Granularity.Value ?? version.Granularity;
        version.Currency = body.Currency.Value ?? version.Currency;
        ApplyKind(version, body);
        if (body.SeasonalWeights.HasValue)
        {
            version.SeasonalWeightsJson = body.SeasonalWeights.Value is { } weights ? BudgetNumbers.WriteList(Weights(weights)) : null;
        }
    }

    /// <summary>Refuses a name already used by another version of the fiscal year.</summary>
    /// <param name="versions">The versions.</param>
    /// <param name="version">The version being saved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task of the check.</returns>
    public static Task EnsureNameIsFreeAsync(IRepository<BudgetVersion> versions, BudgetVersion version, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(versions);
        ArgumentNullException.ThrowIfNull(version);
        return EnsureNameIsFreeCoreAsync(versions, version, cancellationToken);
    }

    /// <summary>Refuses a change of a version that left the draft.</summary>
    /// <param name="version">The version.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The version is not a draft.</exception>
    public static void EnsureDraft(BudgetVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);
        if (!string.Equals(version.Status, BudgetVersionStatuses.Draft, StringComparison.Ordinal))
        {
            throw BudgetErrors.NotDraft();
        }
    }

    /// <summary>Whether the version is an original or revised budget: once approved it is never reopened.</summary>
    /// <param name="versionType">The kind of version.</param>
    /// <returns>Whether it is formal.</returns>
    public static bool IsFormal(string versionType) =>
        string.Equals(versionType, BudgetVersionTypes.Budget, StringComparison.Ordinal) || string.Equals(versionType, BudgetVersionTypes.Revised, StringComparison.Ordinal);

    /// <summary>Tells whether a version is approved or locked.</summary>
    /// <param name="version">The version.</param>
    /// <returns>Whether it is approved or locked.</returns>
    public static bool IsApproved(BudgetVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);
        return string.Equals(version.Status, BudgetVersionStatuses.Approved, StringComparison.Ordinal) || string.Equals(version.Status, BudgetVersionStatuses.Locked, StringComparison.Ordinal);
    }

    private static void ApplyKind(BudgetVersion version, BudgetVersionFields body)
    {
        version.ScenarioKind = body.ScenarioKind.HasValue ? body.ScenarioKind.Value : version.ScenarioKind;
        if (body.VersionType.Value is { } type)
        {
            version.VersionType = type;
            version.ScenarioKind = string.Equals(type, BudgetVersionTypes.Scenario, StringComparison.Ordinal) ? version.ScenarioKind : null;
        }
    }

    private static void CheckWeights(ICollection<ValidationFailure> failures, IReadOnlyList<decimal>? weights)
    {
        if (weights is null)
        {
            return;
        }

        if (weights.Count != 12)
        {
            ContractRules.Add(failures, "seasonal_weights", "The seasonal weights field must contain 12 items.");
        }

        for (var index = 0; index < weights.Count; index++)
        {
            if (weights[index] is < 0m or > 1_000_000m)
            {
                var key = "seasonal_weights." + index.ToString(CultureInfo.InvariantCulture);
                ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field must be between 0 and 1000000.");
            }
        }
    }

    private static async Task EnsureNameIsFreeCoreAsync(IRepository<BudgetVersion> versions, BudgetVersion version, CancellationToken cancellationToken)
    {
        var (id, year, name) = (version.Id, version.FiscalYear, version.Name);
        if (await versions.AnyAsync(v => v.Id != id && v.FiscalYear == year && v.Name == name, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.NameTaken(year);
        }
    }
}
