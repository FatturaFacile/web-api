// <copyright file="SaldosteuersatzSectorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class SaldosteuersatzSectorsTests
{
    [Fact]
    public void All_HoldsDistinctSectorsOrderedByRate()
    {
        var sectors = SaldosteuersatzSectors.All;

        Assert.Equal(sectors.Count, sectors.Select(s => s.Code).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(sectors.Select(s => s.RatePercent).Order(), sectors.Select(s => s.RatePercent));
    }

    [Fact]
    public void All_OffersOnlyRatesThatAConfigurationAccepts() =>
        Assert.All(SaldosteuersatzSectors.All, s => Assert.InRange(s.RatePercent, SwissVatConfig.MinSssRate, SwissVatConfig.MaxSssRate));
}
