// <copyright file="PortalSettingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.UnitTests.Domain.Crm;

public sealed class PortalSettingTests
{
    [Fact]
    public void NewSetting_HasNoValues()
    {
        var setting = new PortalSetting();

        Assert.Null(setting.PortalSlug);
        Assert.False(setting.RequireOtp);
        Assert.False(setting.AllowPartialPayments);
    }

    [Fact]
    public void Mutators_StoreTheirValues()
    {
        var setting = new PortalSetting();
        var tenant = Guid.NewGuid();

        setting.AssignTenant(tenant);
        setting.SetAddress(" acme ", " acme.ch ");
        setting.SetBranding(" https://l ", " https://f ", " #112233 ", " #445566 ");
        setting.SetSupport(" s@a.ch ", " https://p ");
        setting.SetBehavior(requireOtp: true, allowPartialPayments: true);

        Assert.Equal(tenant, setting.TenantId);
        Assert.Equal("acme", setting.PortalSlug);
        Assert.Equal("acme.ch", setting.CustomDomain);
        Assert.Equal("https://l", setting.LogoUrl);
        Assert.Equal("https://f", setting.FaviconUrl);
        Assert.Equal("#112233", setting.PrimaryColor);
        Assert.Equal("#445566", setting.SecondaryColor);
        Assert.Equal("s@a.ch", setting.SupportEmail);
        Assert.Equal("https://p", setting.PrivacyPolicyUrl);
        Assert.True(setting.RequireOtp);
        Assert.True(setting.AllowPartialPayments);

        setting.SetAddress(null, " ");
        Assert.Null(setting.PortalSlug);
        Assert.Null(setting.CustomDomain);
        Assert.Throws<ArgumentOutOfRangeException>(() => setting.SetBranding(null, null, "#1122334", null));
    }
}
