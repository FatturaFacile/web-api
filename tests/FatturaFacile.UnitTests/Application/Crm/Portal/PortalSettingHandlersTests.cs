// <copyright file="PortalSettingHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Portal;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Portal;

public sealed class PortalSettingHandlersTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<PortalSetting> _settings = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public PortalSettingHandlersTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
    }

    [Fact]
    public async Task Get_WithoutRow_ReturnsTheDefaultsForTheTenant()
    {
        var handler = new GetPortalSettingQueryHandler(_settings, _tenants.Object, TestMapper.Create());

        var dto = await handler.Handle(new GetPortalSettingQuery(), CancellationToken.None);

        Assert.Null(dto.Id);
        Assert.Equal(Tenant, dto.TenantId);
        Assert.False(dto.RequireOtp);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_WithRow_MapsIt()
    {
        var setting = new PortalSetting();
        setting.AssignTenant(Tenant);
        setting.SetAddress("acme", null);
        _settings.Items.Add(setting);
        var handler = new GetPortalSettingQueryHandler(_settings, _tenants.Object, TestMapper.Create());

        var dto = await handler.Handle(new GetPortalSettingQuery(), CancellationToken.None);

        Assert.Equal(setting.Id, dto.Id);
        Assert.Equal("acme", dto.PortalSlug);
    }

    [Fact]
    public async Task Save_WithoutRow_CreatesItForTheTenantAndLowercasesTheAddress()
    {
        var command = new SavePortalSettingCommand
        {
            PortalSlug = Set<string?>("ACME"),
            CustomDomain = Set<string?>("Portal.Acme.CH"),
            LogoUrl = Set<string?>("https://x.ch/l.png"),
            PrimaryColor = Set<string?>("#112233"),
            SupportEmail = Set<string?>("s@x.ch"),
            RequireOtp = Set<bool?>(true),
        };

        var dto = await CreateSaveHandler().Handle(command, CancellationToken.None);

        var created = Assert.Single(_settings.Added);
        Assert.Equal(Tenant, created.TenantId);
        Assert.Equal("acme", dto.PortalSlug);
        Assert.Equal("portal.acme.ch", dto.CustomDomain);
        Assert.Equal("https://x.ch/l.png", dto.LogoUrl);
        Assert.Equal("#112233", dto.PrimaryColor);
        Assert.Equal("s@x.ch", dto.SupportEmail);
        Assert.True(dto.RequireOtp);
        Assert.False(dto.AllowPartialPayments);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_WithoutFields_CreatesAnEmptyRow()
    {
        var dto = await CreateSaveHandler().Handle(new SavePortalSettingCommand(), CancellationToken.None);

        Assert.Single(_settings.Added);
        Assert.Null(dto.PortalSlug);
    }

    [Fact]
    public async Task Save_WithRow_UpdatesOnlyTheSuppliedGroups()
    {
        var setting = new PortalSetting();
        setting.AssignTenant(Tenant);
        setting.SetAddress("acme", "a.acme.ch");
        setting.SetBranding("https://x.ch/l.png", "https://x.ch/f.png", "#111111", "#222222");
        setting.SetSupport("s@x.ch", "https://x.ch/p");
        setting.SetBehavior(true, true);
        _settings.Items.Add(setting);
        var handler = CreateSaveHandler();

        _ = await handler.Handle(new SavePortalSettingCommand { PortalSlug = Set<string?>("NEW") }, CancellationToken.None);
        Assert.Equal("new", setting.PortalSlug);
        Assert.Equal("a.acme.ch", setting.CustomDomain);

        _ = await handler.Handle(new SavePortalSettingCommand { CustomDomain = Set<string?>(null) }, CancellationToken.None);
        Assert.Null(setting.CustomDomain);

        _ = await handler.Handle(new SavePortalSettingCommand { SecondaryColor = Set<string?>("#333333") }, CancellationToken.None);
        Assert.Equal("#333333", setting.SecondaryColor);
        Assert.Equal("#111111", setting.PrimaryColor);
        Assert.Equal("https://x.ch/f.png", setting.FaviconUrl);

        _ = await handler.Handle(new SavePortalSettingCommand { PrivacyPolicyUrl = Set<string?>(null) }, CancellationToken.None);
        Assert.Null(setting.PrivacyPolicyUrl);
        Assert.Equal("s@x.ch", setting.SupportEmail);

        _ = await handler.Handle(new SavePortalSettingCommand { AllowPartialPayments = Set<bool?>(null) }, CancellationToken.None);
        Assert.False(setting.AllowPartialPayments);
        Assert.True(setting.RequireOtp);

        _ = await handler.Handle(new SavePortalSettingCommand(), CancellationToken.None);
        Assert.True(setting.RequireOtp);
        Assert.Empty(_settings.Added);
    }

    [Fact]
    public async Task Save_WithoutTenant_IsForbidden()
    {
        _tenants.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var handler = CreateSaveHandler();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new SavePortalSettingCommand(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private SavePortalSettingCommandHandler CreateSaveHandler() =>
        new(_settings, _tenants.Object, _unitOfWork.Object, TestMapper.Create());
}
