// <copyright file="BudgetDriverGenerator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Writes the lines of a driver: quantity times rate spread over its periods.</summary>
/// <param name="store">The dimension checks.</param>
public sealed class BudgetDriverGenerator(BudgetLineStore store)
{
    /// <summary>Replaces the lines of a driver on the sheet; an inactive driver writes none.</summary>
    /// <param name="version">The version.</param>
    /// <param name="driver">The driver.</param>
    /// <param name="sheet">The lines of the version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines written.</returns>
    public Task<IReadOnlyList<BudgetLine>> GenerateAsync(BudgetVersion version, BudgetDriver driver, BudgetLineSheet sheet, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(driver);
        ArgumentNullException.ThrowIfNull(sheet);
        return GenerateCoreAsync(version, driver, sheet, cancellationToken);
    }

    private async Task<IReadOnlyList<BudgetLine>> GenerateCoreAsync(BudgetVersion version, BudgetDriver driver, BudgetLineSheet sheet, CancellationToken cancellationToken)
    {
        sheet.Release(driver.Id);
        if (!driver.IsActive)
        {
            return [];
        }

        var key = new BudgetLineKey(driver.AccountId, driver.CostCenterId, driver.ProjectId);
        await store.EnsureDimensionsAsync(key, cancellationToken).ConfigureAwait(false);
        var amounts = BudgetDriverRules.Spread(version, driver, BudgetNumbers.Round(driver.Quantity * driver.Rate, 2));
        var written = new List<BudgetLine>(amounts.Count);
        foreach (var (period, amount) in amounts.OrderBy(a => a.Key))
        {
            var values = new BudgetLineValues(amount, BudgetLineSources.Driver) { DriverId = driver.Id, Notes = driver.Name };
            written.Add(await sheet.WriteAsync(key, period, values, cancellationToken).ConfigureAwait(false));
        }

        return written;
    }
}
