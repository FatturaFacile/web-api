// <copyright file="SettingsSliceHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.DocumentQuota;
using FatturaFacile.Application.Settings.ExchangeRates;
using FatturaFacile.Application.Settings.Preferences;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Settings;

public sealed class SettingsSliceHandlerTests
{
    private static readonly DateTime Now = new(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc);
    private readonly Tenant _tenant = new("Acme", "Acme SA", "CH", "CHF");
    private readonly InMemoryRepository<Tenant> _tenants;
    private readonly Mock<ITenantProvider> _provider = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly IDateTimeProvider _clock = Mock.Of<IDateTimeProvider>(c => c.UtcNow == Now);

    public SettingsSliceHandlerTests()
    {
        _tenants = new InMemoryRepository<Tenant>(_tenant);
        _provider.SetupGet(p => p.TenantId).Returns(_tenant.Id);
    }

    [Fact]
    public async Task Quota_WithoutALimit_IsDisabled()
    {
        var dto = await Quota(invoices: 3, commercial: 5).Handle(new GetDocumentQuotaQuery(), CancellationToken.None);

        Assert.False(dto.Enabled);
        Assert.Null(dto.Limit);
        Assert.Null(dto.Remaining);
        Assert.Equal("3.5", dto.Used);
        Assert.Equal(2026, dto.Year);
    }

    [Fact]
    public async Task Quota_WithALimit_ReportsTheRemainingPoints_EvenWhenNegative()
    {
        _tenant.ChangeDocumentQuotaPoints(10m);
        var within = await Quota(invoices: 2, commercial: 10).Handle(new GetDocumentQuotaQuery(), CancellationToken.None);
        var over = await Quota(invoices: 12, commercial: 0).Handle(new GetDocumentQuotaQuery(), CancellationToken.None);

        Assert.True(within.Enabled);
        Assert.Equal("10.0", within.Limit);
        Assert.Equal("3.0", within.Used);
        Assert.Equal("7.0", within.Remaining);
        Assert.Equal("-2.0", over.Remaining);
    }

    [Fact]
    public async Task Quota_RejectsNullRequestsAndMissingTenants()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Quota(0, 0).Handle(null!, CancellationToken.None));
        _provider.SetupGet(p => p.TenantId).Returns((Guid?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Quota(0, 0).Handle(new GetDocumentQuotaQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task Users_ListTheMembersOfTheTenantWithTheirModuleLevels()
    {
        var other = Guid.CreateVersion7();
        var alice = Guid.CreateVersion7();
        var bob = Guid.CreateVersion7();
        var ghost = Guid.CreateVersion7();
        var carol = Guid.CreateVersion7();
        var aliceMembership = new TenantMembership(_tenant.Id, alice, TenantRoles.Admin);
        aliceMembership.ReplacePermissions(["sales.write", "deny:system", "inventory.read", "deny:billing.write"]);
        var bobMembership = new TenantMembership(_tenant.Id, bob);
        bobMembership.Suspend(Now);
        var memberships = new InMemoryRepository<TenantMembership>(
            aliceMembership,
            bobMembership,
            new TenantMembership(_tenant.Id, ghost),
            new TenantMembership(other, carol));
        var modules = new InMemoryRepository<ModulePermission>(
            new ModulePermission("sales", ModuleAccessLevel.Write, [TenantRoles.Wildcard]),
            new ModulePermission("sales", ModuleAccessLevel.Read, [TenantRoles.Wildcard]),
            new ModulePermission("system", ModuleAccessLevel.Write, [TenantRoles.Admin]),
            new ModulePermission("inventory", ModuleAccessLevel.Read, [TenantRoles.Wildcard]),
            new ModulePermission("billing", ModuleAccessLevel.Write, [TenantRoles.Wildcard]));
        var directory = new Mock<IMemberDirectory>();
        directory
            .Setup(d => d.ListAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new MemberAccount(bob, "bob", "bob@acme.ch", true, Now.AddMinutes(-1), 2, Now.AddDays(-2)),
                new MemberAccount(alice, "Alice", "alice@acme.ch", true, Now.AddMinutes(15), 5, Now.AddDays(-10)),
                new MemberAccount(carol, "Carol", "carol@other.ch", true, null, 0, null),
            ]);
        var handler = new ListTenantUsersQueryHandler(memberships, modules, directory.Object, _provider.Object, _clock);

        var members = await handler.Handle(new ListTenantUsersQuery(), CancellationToken.None);

        Assert.Equal(["Alice", "bob"], members.Select(m => m.Name));
        var first = members[0];
        Assert.True(first.Locked);
        Assert.Equal(Now.AddMinutes(15), first.LockedUntil);
        Assert.Equal(5, first.FailedAttempts);
        Assert.Equal(TenantRoles.Admin, first.Role);
        Assert.False(first.Suspended);
        Assert.Equal("write", first.Modules["sales"]);
        Assert.Equal("blocked", first.Modules["system"]);
        Assert.Equal("read", first.Modules["inventory"]);
        Assert.Equal("read", first.Modules["billing"]);
        Assert.Equal(4, first.Modules.Count);
        Assert.Null(first.CustomRoleId);
        Assert.Empty(first.TeamIds);
        var second = members[1];
        Assert.False(second.Locked);
        Assert.Null(second.LockedUntil);
        Assert.True(second.Suspended);
        Assert.Empty(second.Modules);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Sync_CreatesTheMissingPairsAndUpdatesTheExistingOnes()
    {
        var today = DateOnly.FromDateTime(Now);
        var existing = new ExchangeRate("EUR", "CHF", today, 0.9m);
        var stale = new ExchangeRate("EUR", "USD", today.AddDays(-1), 1m);
        var repository = new InMemoryRepository<ExchangeRate>(existing, stale);
        var provider = new Mock<IExchangeRateProvider>();
        provider
            .Setup(p => p.GetRatesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([new ExchangeRateQuote("EUR", "CHF", 0.95m), new ExchangeRateQuote("EUR", "USD", 1.1m), new ExchangeRateQuote("EUR", "GBP", 0.85m)]);
        var handler = new SyncExchangeRatesCommandHandler(repository, provider.Object, _clock, _unitOfWork.Object);

        var result = await handler.Handle(new SyncExchangeRatesCommand(), CancellationToken.None);

        Assert.Equal("2026-12-05", result.EffectiveDate);
        Assert.Equal(3, result.SyncedPairs);
        Assert.Equal(0.95m, existing.Rate);
        Assert.Equal(1m, stale.Rate);
        Assert.Equal(["USD", "GBP"], repository.Added.Select(r => r.Target));
        Assert.All(repository.Added, r => Assert.Equal(today, r.EffectiveDate));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Sync_WithADuplicatedQuote_CreatesThePairOnce()
    {
        var repository = new InMemoryRepository<ExchangeRate>();
        var provider = new Mock<IExchangeRateProvider>();
        provider
            .Setup(p => p.GetRatesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([new ExchangeRateQuote("EUR", "JPY", 160m), new ExchangeRateQuote("EUR", "JPY", 161m)]);

        _ = await new SyncExchangeRatesCommandHandler(repository, provider.Object, _clock, _unitOfWork.Object).Handle(new SyncExchangeRatesCommand(), CancellationToken.None);

        Assert.Single(repository.Added);
        Assert.Equal(161m, repository.Added[0].Rate);
    }

    [Fact]
    public async Task GetPreferences_ReturnsEveryGroup_AndRequiresATenant()
    {
        var handler = new GetPreferencesQueryHandler(_tenants, _provider.Object);

        var all = await handler.Handle(new GetPreferencesQuery(), CancellationToken.None);

        Assert.Equal(13, all.Count);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        _provider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPreferencesQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task UpdatePreferences_StoresTheFilteredValuesAndSaves()
    {
        var handler = new UpdatePreferencesCommandHandler(_tenants, _provider.Object, _unitOfWork.Object);

        var stored = await handler.Handle(new UpdatePreferencesCommand("company", Json(/*lang=json,strict*/ """{ "city": " Lugano ", "junk": 1 }""")), CancellationToken.None);

        Assert.Equal("Lugano", stored.GetProperty("city").GetString());
        Assert.False(stored.TryGetProperty("junk", out _));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task UpdatePreferences_UnknownGroupsAndMissingTenants_AreNotFound()
    {
        var handler = new UpdatePreferencesCommandHandler(_tenants, _provider.Object, _unitOfWork.Object);

        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new UpdatePreferencesCommand("nope", Json("{}")), CancellationToken.None));
        _provider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new UpdatePreferencesCommand("company", Json("{}")), CancellationToken.None));

        Assert.Equal("unknown_preference_group", unknown.Code);
    }

    [Fact]
    public async Task UpdatePreferencesValidator_ReportsEveryOptionError()
    {
        var validator = new UpdatePreferencesCommandValidator(new InMemoryRepository<FatturaFacile.Domain.Catalog.PaymentTerm>());

        var invalid = await validator.ValidateAsync(new UpdatePreferencesCommand("invoice", Json(/*lang=json,strict*/ """{ "reminder_max_level": 9, "footer_text": 1 }""")));
        var valid = await validator.ValidateAsync(new UpdatePreferencesCommand("invoice", Json(/*lang=json,strict*/ """{ "reminder_max_level": 2 }""")));

        Assert.Equal(["footer_text", "reminder_max_level"], invalid.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(valid.IsValid);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private GetDocumentQuotaQueryHandler Quota(int invoices, int commercial)
    {
        var counter = new Mock<IDocumentUsageCounter>();
        counter.Setup(c => c.CountInvoicesAsync(2026, It.IsAny<CancellationToken>())).ReturnsAsync(invoices);
        counter.Setup(c => c.CountCommercialDocumentsAsync(2026, It.IsAny<CancellationToken>())).ReturnsAsync(commercial);
        return new GetDocumentQuotaQueryHandler(_tenants, _provider.Object, counter.Object, _clock);
    }
}
