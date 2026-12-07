// <copyright file="LedgerCountryReturnsAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CountryReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerCountryReturnsAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    public static TheoryData<string> Paths =>
    [
        DatevRoot + March,
        UstvaRoot + March,
        UstvaRoot + "/export" + March,
        Modelo303Root + March,
        Modelo303Root + "/export" + March,
        Modelo390Root + "?year=2026",
        Ca3Root + March,
        Ca3Root + "/export" + March,
        SiiRoot + "/issued/export" + March,
    ];

    [Theory]
    [MemberData(nameof(Paths))]
    public async Task Access_NeedsAuthenticationTheLedgerModuleAndAccountingAccess(string path)
    {
        var world = await factory.SeedLedgerWorldAsync("CrAccess" + Math.Abs(path.GetHashCode(StringComparison.Ordinal)).ToString(System.Globalization.CultureInfo.InvariantCulture));
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var anonymousRead = await anonymous.GetAtAsync(path);
        using var deniedRead = await denied.GetAtAsync(path);
        using var readerRead = await reader.GetAtAsync(path);
        using var ownerRead = await owner.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ownerRead.StatusCode);
    }
}
