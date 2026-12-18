// <copyright file="TimeEntryPricing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Prices one entry from the stated rates or, where missing, from the rate cards.</summary>
/// <param name="rates">The rate resolution.</param>
public sealed class TimeEntryPricing(TimesheetRates rates)
{
    /// <summary>Writes role, rates and totals on the entry from its hours, day and billability.</summary>
    /// <param name="project">The project.</param>
    /// <param name="entry">The entry.</param>
    /// <param name="role">The role used to pick the card.</param>
    /// <param name="customCost">The stated hourly cost.</param>
    /// <param name="customCharge">The stated hourly charge.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(PrjProject project, PrjTimeEntry entry, string? role, decimal? customCost, decimal? customCharge, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(entry);
        return ApplyCoreAsync(project, entry, role, customCost, customCharge, cancellationToken);
    }

    private async Task ApplyCoreAsync(PrjProject project, PrjTimeEntry entry, string? role, decimal? customCost, decimal? customCharge, CancellationToken cancellationToken)
    {
        var cost = customCost;
        var charge = entry.IsBillable ? customCharge : 0m;
        if (cost is null || charge is null)
        {
            var found = await rates.ResolveAsync(project, entry.UserId, role, entry.WorkDate, entry.IsBillable, cancellationToken).ConfigureAwait(false);
            cost ??= found.Cost;
            charge ??= found.Charge;
        }

        entry.Role = role;
        entry.CostRate = CostFigures.Amount(cost.Value);
        entry.ChargeRate = CostFigures.Amount(charge.Value);
        entry.TotalCost = CostFigures.Amount(entry.HoursWorked * entry.CostRate);
        entry.TotalCharge = CostFigures.Amount(entry.HoursWorked * entry.ChargeRate);
    }
}
