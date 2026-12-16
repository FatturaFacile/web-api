// <copyright file="BudgetGridWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>Writes a column of the grid into the months it covers.</summary>
public static class BudgetGridWriter
{
    /// <summary>Splits amount and quantity over the months and writes the lines.</summary>
    /// <param name="sheet">The lines of the version.</param>
    /// <param name="slot">The column.</param>
    /// <param name="key">The combination.</param>
    /// <param name="values">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changes per month.</returns>
    public static Task<IReadOnlyList<BudgetGridChange>> WriteAsync(
        BudgetLineSheet sheet,
        BudgetGridSlotDto slot,
        BudgetLineKey key,
        BudgetGridCellValues values,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        ArgumentNullException.ThrowIfNull(slot);
        ArgumentNullException.ThrowIfNull(values);
        return WriteCoreAsync(sheet, slot, key, values, cancellationToken);
    }

    private static async Task<IReadOnlyList<BudgetGridChange>> WriteCoreAsync(
        BudgetLineSheet sheet,
        BudgetGridSlotDto slot,
        BudgetLineKey key,
        BudgetGridCellValues values,
        CancellationToken cancellationToken)
    {
        var parts = slot.ToPeriod - slot.FromPeriod + 1;
        var amounts = BudgetGridSlots.Split(values.Amount, parts, 2);
        var quantities = values.Quantity is { } quantity ? BudgetGridSlots.Split(quantity, parts, 3) : null;
        var changes = new List<BudgetGridChange>(parts);
        for (var index = 0; index < parts; index++)
        {
            var period = slot.FromPeriod + index;
            var before = sheet.Find(key, period)?.Amount;
            var line = new BudgetLineValues(amounts[index], BudgetLineSources.Manual)
            {
                Notes = values.Notes,
                Quantity = quantities?[index],
                UnitPrice = values.UnitPrice is { } price ? BudgetNumbers.Round(price, 4) : null,
            };
            _ = await sheet.WriteAsync(key, period, line, cancellationToken).ConfigureAwait(false);
            changes.Add(new BudgetGridChange(period, before, amounts[index]));
        }

        return changes;
    }
}
