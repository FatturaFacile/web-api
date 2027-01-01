// <copyright file="VendorNcrReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.Settings;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads the non-conformity reports of a supplier and the quality points they cost.</summary>
/// <param name="reports">The non-conformity reports.</param>
/// <param name="settings">The penalty points of the reports.</param>
public sealed class VendorNcrReader(ISupplierNcrSource reports, ProcurementSettingsService settings)
{
    /// <summary>Counts the reports of a period and their penalty.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of reports and the points to subtract from the quality component.</returns>
    public async Task<(int Total, decimal Penalty)> ReadAsync(Guid supplierId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var counted = await reports.CountAsync(supplierId, new ProcurementPeriod(from, to), cancellationToken).ConfigureAwait(false);
        if (counted.Total == 0)
        {
            return (0, 0m);
        }

        var points = await settings.ForTenantAsync(cancellationToken).ConfigureAwait(false);
        var penalty = (counted.Minor * points.NcrPenaltyMinor) + (counted.Major * points.NcrPenaltyMajor) + (counted.Critical * points.NcrPenaltyCritical);
        return (counted.Total, penalty);
    }
}
