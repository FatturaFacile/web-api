// <copyright file="PackingSsccAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Allocates the SSCC-18 of a closed parcel (Laravel "nextSscc"): extension digit 0, the GS1 company prefix of the load units
/// and a serial reference.
/// </summary>
/// <param name="parcels">The parcels.</param>
public sealed class PackingSsccAllocator(IRepository<ShipmentParcel> parcels)
{
    /// <summary>Allocates the next SSCC of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An SSCC no live parcel has.</returns>
    public async Task<string> NextAsync(CancellationToken cancellationToken)
    {
        var serial = await parcels.CountAsync(p => p.SsccCode != null, cancellationToken).ConfigureAwait(false) + 1L;
        while (true)
        {
            var sscc = LoadUnitIdentifiers.Sscc(LoadUnitIdentifiers.CompanyPrefix, serial, PackingWorkbenchRules.SsccExtensionDigit);
            if (!await parcels.AnyAsync(p => p.SsccCode == sscc, cancellationToken).ConfigureAwait(false))
            {
                return sscc;
            }

            serial++;
        }
    }
}
