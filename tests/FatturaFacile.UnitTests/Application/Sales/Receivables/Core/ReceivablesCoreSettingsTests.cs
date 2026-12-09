// <copyright file="ReceivablesCoreSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Core;

public sealed class ReceivablesCoreSettingsTests
{
    private readonly ReceivablesCoreScenario _scenario = new();

    [Fact]
    public void Text_FormatsMoneyAndDays()
    {
        Assert.Equal("1.01", ReceivablesText.Money(1.005m));
        Assert.Equal("-2.50", ReceivablesText.Money(-2.5m));
        Assert.Equal("3.00", ReceivablesText.MoneyOrNull(3m));
        Assert.Null(ReceivablesText.MoneyOrNull(null));
        Assert.Equal("2026-06-15", ReceivablesText.Day(new DateOnly(2026, 6, 15)));
    }

    [Fact]
    public async Task Settings_DefaultToBlockModeWithoutThresholdAndWithTheTenantCurrency()
    {
        var settings = _scenario.Harness.Settings;

        Assert.Equal(CreditStatuses.ModeBlock, await settings.CreditCheckModeAsync(CancellationToken.None));
        Assert.Null(await settings.BlockOverdueDaysAsync(CancellationToken.None));
        Assert.Equal("EUR", await settings.DefaultCurrencyAsync(CancellationToken.None));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "credit_check_mode": "warn" }""", "warn")]
    [InlineData(/*lang=json,strict*/ """{ "credit_check_mode": "off" }""", "off")]
    [InlineData(/*lang=json,strict*/ """{ "credit_check_mode": "block" }""", "block")]
    [InlineData(/*lang=json,strict*/ """{ "credit_check_mode": "strange" }""", "block")]
    [InlineData(/*lang=json,strict*/ """{ "credit_check_mode": 5 }""", "block")]
    [InlineData(/*lang=json,strict*/ """{ "other": true }""", "block")]
    public async Task Settings_ReadTheCreditCheckModeAndFallBackToBlock(string preferences, string expected)
    {
        _scenario.SetSalesPreferences(preferences);

        Assert.Equal(expected, await _scenario.Harness.Settings.CreditCheckModeAsync(CancellationToken.None));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "credit_block_overdue_days": 45 }""", 45)]
    [InlineData(/*lang=json,strict*/ """{ "credit_block_overdue_days": "30" }""", 30)]
    [InlineData(/*lang=json,strict*/ """{ "credit_block_overdue_days": "soon" }""", null)]
    [InlineData(/*lang=json,strict*/ """{ "credit_block_overdue_days": 1.5 }""", null)]
    [InlineData(/*lang=json,strict*/ """{ "credit_block_overdue_days": true }""", null)]
    public async Task Settings_ReadTheOverdueThreshold(string preferences, int? expected)
    {
        _scenario.SetSalesPreferences(preferences);

        Assert.Equal(expected, await _scenario.Harness.Settings.BlockOverdueDaysAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Settings_WithoutATenantUseTheFallbackValues()
    {
        var tenants = new InMemoryRepository<Tenant>();
        var noTenant = new Mock<ITenantProvider>();
        noTenant.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var settings = new ReceivablesSettings(tenants, noTenant.Object);

        Assert.Equal(CreditStatuses.ModeBlock, await settings.CreditCheckModeAsync(CancellationToken.None));
        Assert.Null(await settings.BlockOverdueDaysAsync(CancellationToken.None));
        Assert.Equal("EUR", await settings.DefaultCurrencyAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Settings_UnknownTenantUsesTheFallbackCurrency()
    {
        var tenants = new InMemoryRepository<Tenant>();

        var settings = new ReceivablesSettings(tenants, _scenario.Harness.TenantProvider.Object);

        Assert.Equal("EUR", await settings.DefaultCurrencyAsync(CancellationToken.None));
        Assert.Equal(CreditStatuses.ModeBlock, await settings.CreditCheckModeAsync(CancellationToken.None));
    }

    [Theory]
    [InlineData(TenantRoles.Owner, true)]
    [InlineData(TenantRoles.Admin, true)]
    [InlineData(TenantRoles.Accountant, true)]
    [InlineData(CreditManagerGuard.SalesManagerRole, true)]
    [InlineData(TenantRoles.Member, false)]
    [InlineData(TenantRoles.AccountantReadonly, false)]
    public async Task Guard_AllowsTheManagerRolesOnly(string role, bool expected)
    {
        var harness = _scenario.Harness;
        harness.Memberships.Items.Add(new TenantMembership(harness.Tenant.Id, harness.UserId, role));
        harness.TenantProvider.SetupGet(t => t.TenantId).Returns(harness.Tenant.Id);

        Assert.Equal(expected, await harness.Guard.IsManagerAsync(CancellationToken.None));
        if (expected)
        {
            await harness.Guard.EnsureManagerAsync(CancellationToken.None);
        }
        else
        {
            _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => harness.Guard.EnsureManagerAsync(CancellationToken.None));
        }
    }

    [Fact]
    public async Task Guard_RefusesAUserWithoutMembershipAndAnAnonymousCaller()
    {
        var harness = _scenario.Harness;

        Assert.False(await harness.Guard.IsManagerAsync(CancellationToken.None));

        var anonymous = new Mock<ICurrentUserService>();
        anonymous.SetupGet(u => u.UserId).Returns((Guid?)null);
        var guard = new CreditManagerGuard(harness.Memberships, anonymous.Object, harness.TenantProvider.Object);
        Assert.False(await guard.IsManagerAsync(CancellationToken.None));

        var noTenant = new Mock<ITenantProvider>();
        noTenant.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var lost = new CreditManagerGuard(harness.Memberships, harness.CurrentUser.Object, noTenant.Object);
        Assert.False(await lost.IsManagerAsync(CancellationToken.None));
        Assert.Contains(TenantRoles.Owner, CreditManagerGuard.ManagerRoles);
    }

    [Fact]
    public void Registration_AddsTheServicesAsScoped()
    {
        var services = new ServiceCollection().AddReceivables();

        Assert.Equal(16, services.Count);
        Assert.All(services, d => Assert.Equal(ServiceLifetime.Scoped, d.Lifetime));
        Assert.Contains(services, d => d.ServiceType == typeof(CustomerCreditEvaluator));
        Assert.Contains(services, d => d.ServiceType == typeof(DsoReader));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivablesRegistration.AddReceivables(null!));
    }
}
