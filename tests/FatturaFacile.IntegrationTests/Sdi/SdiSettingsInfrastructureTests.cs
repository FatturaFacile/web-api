// <copyright file="SdiSettingsInfrastructureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Sdi;
using FatturaFacile.Infrastructure.SwissFiscal;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Sdi;

public sealed class SdiSettingsInfrastructureTests
{
    [Theory]
    [InlineData("8.8.8.8", false, true)]
    [InlineData("127.0.0.1", false, false)]
    [InlineData("10.0.0.5", false, false)]
    [InlineData("localhost", false, false)]
    [InlineData("localhost", true, true)]
    [InlineData("host.invalid", false, false)]
    [InlineData("https://example.com", true, false)]
    [InlineData("two words", true, false)]
    public async Task HostChecker_AllowsPublicHostsOnly_UnlessThePrivateOnesAreEnabled(string host, bool allowPrivate, bool expected)
    {
        var checker = new DnsPublicHostChecker(Options.Create(new SdiOptions { AllowPrivateMailHosts = allowPrivate }));

        Assert.Equal(expected, await checker.IsAllowedAsync(host, CancellationToken.None));
    }

    [Fact]
    public void QrCodeEncoder_ReturnsTheModulesWithoutQuietZone()
    {
        var modules = new SwissQrCodeEncoder().Encode("SPC");

        Assert.Equal(21, modules.Size);
        Assert.True(modules.IsDark(0, 0));
        Assert.False(modules.IsDark(1, 1));
        Assert.True(modules.IsDark(0, 20));
    }
}
