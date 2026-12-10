// <copyright file="MobileDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;

namespace FatturaFacile.UnitTests.Domain.Mobile;

public sealed class MobileDomainTests
{
    private static readonly DateTime At = new(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Platforms_ListTheSupportedPlatforms() =>
        Assert.Equal(["ios", "android", "android_rugged_zebra"], MobilePlatforms.All);

    [Theory]
    [InlineData(MobilePlatforms.Ios, PushProviders.Apns)]
    [InlineData(MobilePlatforms.Android, PushProviders.Fcm)]
    [InlineData(MobilePlatforms.AndroidRuggedZebra, PushProviders.Fcm)]
    [InlineData("unknown", PushProviders.Fcm)]
    public void PushProviders_DefaultToApnsForIosAndFcmForTheRest(string platform, string expected)
    {
        Assert.Equal(expected, PushProviders.DefaultFor(platform));
        Assert.Equal(["fcm", "apns"], PushProviders.All);
    }

    [Fact]
    public void DocumentTypes_ListThePayrollDocuments() =>
        Assert.Equal(["payslip", "cu", "lohnausweis"], PayslipDocumentTypes.All);

    [Fact]
    public void ANewDevice_IsActiveAndNeedsNoWipe()
    {
        var device = new MobileDeviceSession();

        Assert.False(device.IsRevoked);
        Assert.False(device.NeedsWipe);
        Assert.Equal(MobilePlatforms.Android, device.Platform);
    }

    [Fact]
    public void Revoke_CutsTheAccessAndRequestsTheWipe()
    {
        var device = new MobileDeviceSession { WipeAcknowledgedAt = At.AddDays(-1) };

        device.Revoke(At, "lost_or_stolen");

        Assert.True(device.IsRevoked);
        Assert.Equal(At, device.RevokedAt);
        Assert.Equal("lost_or_stolen", device.RevokeReason);
        Assert.Equal(At, device.WipeRequestedAt);
        Assert.Null(device.WipeAcknowledgedAt);
        Assert.True(device.NeedsWipe);
    }

    [Fact]
    public void NeedsWipe_EndsWhenTheDeviceConfirmsTheWipe()
    {
        var device = new MobileDeviceSession();
        device.Revoke(At, "admin_revoked");

        device.WipeAcknowledgedAt = At.AddMinutes(5);

        Assert.True(device.IsRevoked);
        Assert.False(device.NeedsWipe);
    }

    [Fact]
    public void Reactivate_LiftsEveryTraceOfTheRevocation()
    {
        var device = new MobileDeviceSession();
        device.Revoke(At, "lost_or_stolen");

        device.Reactivate();

        Assert.False(device.IsRevoked);
        Assert.Null(device.RevokedAt);
        Assert.Null(device.RevokeReason);
        Assert.Null(device.WipeRequestedAt);
        Assert.Null(device.WipeAcknowledgedAt);
        Assert.False(device.NeedsWipe);
    }

    [Fact]
    public void Entities_TakeTheirTenant()
    {
        var tenant = Guid.NewGuid();
        var device = new MobileDeviceSession();
        var manifest = new MobileOfflineCacheManifest();
        var document = new PayslipDocument();

        device.AssignTenant(tenant);
        manifest.AssignTenant(tenant);
        document.AssignTenant(tenant);

        Assert.Equal(tenant, device.TenantId);
        Assert.Equal(tenant, manifest.TenantId);
        Assert.Equal(tenant, document.TenantId);
        Assert.Equal(PayslipDocumentTypes.Payslip, document.DocumentType);
    }
}
