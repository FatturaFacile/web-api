// <copyright file="OpenBankingAndDownloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.OpenBanking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Infrastructure.OpenApiInvoice;
using FatturaFacile.Infrastructure.Treasury;
using FatturaFacile.IntegrationTests.Networking;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FatturaFacile.IntegrationTests.Helpers;

/// <summary>The bank simulators, their registration and the download of signed addresses.</summary>
public sealed class OpenBankingAndDownloadTests
{
    private static readonly DateOnly Day = new(2026, 3, 2);

    [Theory]
    [InlineData("sandbox", "CH93 0076", "CHF", 12500, 6)]
    [InlineData("sandbox", "IT60 X054", "EUR", 12500, 6)]
    [InlineData("local", "CH93 0076", "EUR", 0, 0)]
    public async Task Simulator_OnlyTheSandboxHasMoneyAndMovements(string driver, string iban, string currency, int amount, int movements)
    {
        var gateway = new SimulatedOpenBankingGateway(driver, production: false, Clock());

        var grant = await gateway.RequestConsentAsync(iban, default);
        var balance = await gateway.AccountBalanceAsync(grant.AccessToken, iban, default);
        var rows = await gateway.TransactionsAsync(grant.AccessToken, iban, Day, Day.AddDays(1), default);
        var again = await gateway.TransactionsAsync(grant.AccessToken, iban, Day, Day.AddDays(1), default);
        var status = await gateway.PaymentStatusAsync(grant.AccessToken, "payment", default);

        Assert.Equal((driver, true), (gateway.Name, gateway.IsAvailable));
        Assert.Equal((currency, amount), (balance.Currency, balance.Balance));
        Assert.Equal(movements, rows.Count);
        Assert.Equal(rows, again);
        Assert.Equal("simulated", status);
    }

    [Fact]
    public async Task Simulator_IsRefusedInProduction()
    {
        var gateway = new SimulatedOpenBankingGateway("sandbox", production: true, Clock());

        Assert.False(gateway.IsAvailable);
        _ = await Assert.ThrowsAnyAsync<DomainException>(() => gateway.RequestConsentAsync("CH93", default));
    }

    [Theory]
    [InlineData("local", "local")]
    [InlineData("sandbox", "sandbox")]
    [InlineData("LOCAL", null)]
    [InlineData("acme", null)]
    public void Registration_PicksTheSimulatorOnlyForItsDrivers(string driver, string? simulator)
    {
        var environment = new Mock<IHostEnvironment>();
        environment.SetupGet(e => e.EnvironmentName).Returns(Environments.Development);
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new KeyValuePair<string, string?>(OpenBankingOptions.SectionName + ":Driver", driver)])
            .Build();
        using var provider = new ServiceCollection()
            .AddSingleton(environment.Object)
            .AddSingleton(Clock())
            .AddOpenBankingInfrastructure(configuration)
            .BuildServiceProvider();
        using var scope = provider.CreateScope();

        var gateway = scope.ServiceProvider.GetRequiredService<IOpenBankingGateway>();

        if (simulator is null)
        {
            Assert.IsNotType<SimulatedOpenBankingGateway>(gateway);
        }
        else
        {
            Assert.Equal(simulator, Assert.IsType<SimulatedOpenBankingGateway>(gateway).Name);
        }
    }

    [Theory]
    [InlineData("ok", 200, 2)]
    [InlineData("gone", 410, 0)]
    [InlineData("unreachable", 0, 0)]
    [InlineData("timeout", 0, 0)]
    public async Task Download_ReportsTheStatusAndKeepsOnlyASuccessfulBody(string behaviour, int status, int length)
    {
        var handler = new AsyncHandler((_, _) => behaviour switch
        {
            "ok" => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([1, 2]) }),
            "gone" => Task.FromResult(new HttpResponseMessage(HttpStatusCode.Gone)),
            "unreachable" => throw new HttpRequestException("no route"),
            _ => throw new TaskCanceledException("too slow"),
        });
        var downloader = new HttpOaiAttachmentDownloader(new HttpClient(handler));

        var (code, content) = await downloader.DownloadAsync(new Uri("https://files.example.test/a"), default);

        Assert.Equal((status, length), (code, content?.Length ?? 0));
    }

    private static IDateTimeProvider Clock()
    {
        var clock = new Mock<IDateTimeProvider>();
        clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 3, 2, 12, 0, 0, DateTimeKind.Utc));
        return clock.Object;
    }
}
