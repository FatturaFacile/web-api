// <copyright file="BudgetDriverRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation.Results;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>The form and business rules of the planning drivers.</summary>
public static class BudgetDriverRules
{
    private const decimal MaxValue = 999_999_999_999m;

    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="creating">Whether the required fields must all be there.</param>
    public static void Check(ICollection<ValidationFailure> failures, BudgetDriverFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "name", body.Name, required, 160);
        _ = ContractRules.Filled(failures, "account_id", body.AccountId, required);
        ContractRules.Amount(failures, "quantity", body.Quantity, required, 0m, MaxValue);
        ContractRules.Amount(failures, "rate", body.Rate, required, 0m, MaxValue);
        ContractRules.OneOf(failures, "spread_method", body.SpreadMethod, required, BudgetSpreadMethods.All);
        ClmValidation.Whole(failures, "start_period", body.StartPeriod, required, 1, BudgetPeriods.Count);
        ClmValidation.Whole(failures, "end_period", body.EndPeriod, required, 1, BudgetPeriods.Count);
        CheckPercentages(failures, body.Percentages.Value);
    }

    /// <summary>Writes the sent fields on a driver.</summary>
    /// <param name="driver">The driver.</param>
    /// <param name="body">The form.</param>
    public static void Apply(BudgetDriver driver, BudgetDriverFields body)
    {
        ArgumentNullException.ThrowIfNull(driver);
        ArgumentNullException.ThrowIfNull(body);
        driver.Name = body.Name.Value ?? driver.Name;
        driver.AccountId = body.AccountId.Value ?? driver.AccountId;
        driver.CostCenterId = body.CostCenterId.HasValue ? body.CostCenterId.Value : driver.CostCenterId;
        driver.ProjectId = body.ProjectId.HasValue ? body.ProjectId.Value : driver.ProjectId;
        driver.Quantity = body.Quantity.Value is { } quantity ? BudgetNumbers.Round(quantity, 3) : driver.Quantity;
        driver.Rate = body.Rate.Value is { } rate ? BudgetNumbers.Round(rate, 4) : driver.Rate;
        driver.StartPeriod = body.StartPeriod.Value ?? driver.StartPeriod;
        driver.EndPeriod = body.EndPeriod.Value ?? driver.EndPeriod;
        driver.IsActive = body.IsActive.Value ?? driver.IsActive;
        ApplyRule(driver, body);
    }

    /// <summary>Refuses a driver whose periods or allocation rule cannot be spread.</summary>
    /// <param name="version">The version.</param>
    /// <param name="driver">The driver.</param>
    public static void EnsureSpreadable(BudgetVersion version, BudgetDriver driver)
    {
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(driver);
        _ = Spread(version, driver, 1m);
    }

    /// <summary>Allocates an amount over the periods of a driver by its rule.</summary>
    /// <param name="version">The version.</param>
    /// <param name="driver">The driver.</param>
    /// <param name="total">The amount.</param>
    /// <returns>The amount per period.</returns>
    public static IReadOnlyDictionary<int, decimal> Spread(BudgetVersion version, BudgetDriver driver, decimal total)
    {
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(driver);
        return BudgetSpread.Spread(
            total,
            driver.StartPeriod,
            driver.EndPeriod,
            driver.SpreadMethod,
            BudgetNumbers.ReadList(version.SeasonalWeightsJson),
            BudgetNumbers.ReadList(driver.PercentagesJson));
    }

    private static void ApplyRule(BudgetDriver driver, BudgetDriverFields body)
    {
        driver.SpreadMethod = body.SpreadMethod.Value ?? driver.SpreadMethod;
        if (body.Percentages.HasValue)
        {
            driver.PercentagesJson = BudgetNumbers.WriteList(body.Percentages.Value);
        }

        if (!string.Equals(driver.SpreadMethod, BudgetSpreadMethods.Percentage, StringComparison.Ordinal))
        {
            driver.PercentagesJson = null;
        }
    }

    private static void CheckPercentages(ICollection<ValidationFailure> failures, IReadOnlyList<decimal>? percentages)
    {
        if (percentages is null)
        {
            return;
        }

        if (percentages.Count > BudgetPeriods.Count)
        {
            ContractRules.Add(failures, "percentages", "The percentages field must not have more than 12 items.");
        }

        for (var index = 0; index < percentages.Count; index++)
        {
            var key = "percentages." + index.ToString(CultureInfo.InvariantCulture);
            ContractRules.Amount(failures, key, new Optional<decimal?>(percentages[index]), Presence.Required, 0m, 100m);
        }
    }
}
