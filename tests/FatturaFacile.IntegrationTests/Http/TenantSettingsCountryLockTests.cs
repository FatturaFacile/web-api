// <copyright file="TenantSettingsCountryLockTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Settings.TenantSettings;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class TenantSettingsCountryLockTests(TenantSettingsCountryLockTests.LockedFactory factory) : IClassFixture<TenantSettingsCountryLockTests.LockedFactory>
{
    private const string Path = "/api/v1/settings/tenant";

    [Fact]
    public async Task ChangingTheCountry_WithPostedAccountingData_IsRejected()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var locked = await client.PutAsJsonAsync(Path, new { country = "IT", name = "Not saved" });
        using var show = await client.GetAsync(new Uri(Path, UriKind.Relative));
        var errors = (await locked.ReadJsonAsync()).GetProperty("errors");
        var data = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Contains("country", errors.GetProperty("country")[0].GetString(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal("CH", data.GetProperty("country").GetString());
        Assert.NotEqual("Not saved", data.GetProperty("name").GetString());
    }

    [Fact]
    public async Task KeepingTheCountry_WithPostedAccountingData_IsAllowed()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.PutAsJsonAsync(Path, new { country = "CH", iban = "CH9300762011623852957" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    public sealed class LockedFactory : ApiFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            ArgumentNullException.ThrowIfNull(builder);
            base.ConfigureWebHost(builder);
            _ = builder.ConfigureTestServices(services => services.AddScoped<IPostedAccountingChecker>(_ => new AlwaysPostedChecker()));
        }
    }

    private sealed class AlwaysPostedChecker : IPostedAccountingChecker
    {
        public Task<bool> HasPostedAccountingDataAsync(CancellationToken cancellationToken) => Task.FromResult(true);
    }
}
