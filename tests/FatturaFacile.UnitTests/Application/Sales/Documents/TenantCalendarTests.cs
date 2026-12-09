// <copyright file="TenantCalendarTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Documents;

public sealed class TenantCalendarTests
{
    private static readonly DateTime LateEveningUtc = new(2026, 6, 15, 23, 30, 0, DateTimeKind.Utc);

    private readonly InMemoryRepository<Tenant> _tenants = new();
    private readonly Mock<ITenantProvider> _provider = new();
    private readonly Mock<IDateTimeProvider> _clock = new();

    public TenantCalendarTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(LateEveningUtc);
    }

    [Fact]
    public async Task Today_UsesTheTimeZoneOfTheCompanyPreferences()
    {
        var tenant = AddTenant(/*lang=json,strict*/ """{ "timezone": "Pacific/Auckland" }""");
        _provider.SetupGet(p => p.TenantId).Returns(tenant.Id);

        var today = await CreateCalendar().TodayAsync(CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 6, 16), today);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "timezone": "Not/AZone" }""")]
    [InlineData(/*lang=json,strict*/ """{ "timezone": 5 }""")]
    [InlineData(/*lang=json,strict*/ """{ "city": "Lugano" }""")]
    [InlineData(null)]
    public async Task Today_WithoutAValidTimeZone_IsTheUtcDate(string? company)
    {
        var tenant = company is null ? new Tenant("Acme", "Acme SA") : AddTenant(company);
        if (company is null)
        {
            _tenants.Items.Add(tenant);
        }

        _provider.SetupGet(p => p.TenantId).Returns(tenant.Id);

        var today = await CreateCalendar().TodayAsync(CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 6, 15), today);
    }

    [Fact]
    public async Task Today_WithoutAnActiveOrKnownTenant_IsTheUtcDate()
    {
        _provider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        var withoutTenant = await CreateCalendar().TodayAsync(CancellationToken.None);
        _provider.SetupGet(p => p.TenantId).Returns(Guid.NewGuid());
        var unknownTenant = await CreateCalendar().TodayAsync(CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 6, 15), withoutTenant);
        Assert.Equal(new DateOnly(2026, 6, 15), unknownTenant);
    }

    [Fact]
    public async Task Now_IsTheLocalTimeOfTheTimeZoneOfTheCompanyPreferences()
    {
        var tenant = AddTenant(/*lang=json,strict*/ """{ "timezone": "Pacific/Auckland" }""");
        _provider.SetupGet(p => p.TenantId).Returns(tenant.Id);

        var now = await CreateCalendar().NowAsync(CancellationToken.None);

        Assert.Equal(TimeZoneInfo.ConvertTimeFromUtc(LateEveningUtc, TimeZoneInfo.FindSystemTimeZoneById("Pacific/Auckland")), now);
        Assert.Equal(new DateTime(2026, 6, 16, 11, 30, 0), now);
    }

    [Fact]
    public async Task Now_WithoutAnActiveTenant_IsTheUtcTime()
    {
        _provider.SetupGet(p => p.TenantId).Returns((Guid?)null);

        var now = await CreateCalendar().NowAsync(CancellationToken.None);

        Assert.Equal(LateEveningUtc, now);
    }

    private Tenant AddTenant(string companyPreferences)
    {
        var tenant = new Tenant("Acme", "Acme SA");
        var values = JsonElement.Parse(companyPreferences).Deserialize<Dictionary<string, JsonElement>>() ?? [];
        _ = tenant.UpdatePreferences("company", values);
        _tenants.Items.Add(tenant);
        return tenant;
    }

    private TenantCalendar CreateCalendar() => new(_tenants, _provider.Object, _clock.Object);
}
