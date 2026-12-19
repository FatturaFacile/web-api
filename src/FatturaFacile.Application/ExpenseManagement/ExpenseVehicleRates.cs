// <copyright file="ExpenseVehicleRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Finds the cost per kilometre of a vehicle in the ACI and TCS tables.</summary>
/// <param name="rates">The vehicle rates.</param>
/// <param name="queries">The query executor.</param>
public sealed class ExpenseVehicleRates(IRepository<ExpenseAciVehicleRate> rates, IQueryExecutor queries)
{
    /// <summary>Finds the rate of a vehicle on a day: the rows of the company come before the shared ones, the latest start first, and the bracket asked for wins over the lowest one.</summary>
    /// <param name="source">The table.</param>
    /// <param name="vehicleCode">The code of the vehicle.</param>
    /// <param name="onDate">The day of the journey.</param>
    /// <param name="annualKmBracket">The yearly kilometres the employee names.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate, or null when the table has none.</returns>
    public async Task<ExpenseAciVehicleRate?> FindAsync(string source, string vehicleCode, DateOnly onDate, int? annualKmBracket, CancellationToken cancellationToken)
    {
        var query = rates.Query()
            .Where(r => r.Source == source && r.VehicleCode == vehicleCode)
            .Where(r => r.ValidFrom <= onDate)
            .Where(r => r.ValidTo == null || r.ValidTo >= onDate);
        var rows = await queries.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        var ordered = rows.OrderBy(r => r.TenantId is null ? 1 : 0).ThenByDescending(r => r.ValidFrom).ToList();
        var exact = annualKmBracket is { } bracket ? ordered.Find(r => r.AnnualKmBracket == bracket) : null;
        return exact ?? ordered.OrderBy(r => r.AnnualKmBracket).FirstOrDefault();
    }
}
