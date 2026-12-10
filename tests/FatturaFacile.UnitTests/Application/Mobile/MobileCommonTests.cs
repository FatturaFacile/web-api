// <copyright file="MobileCommonTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Bootstrap;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobileCommonTests
{
    private readonly MobileHarness _h = new();

    [Fact]
    public void PkceChallenge_FollowsTheExampleOfRfc7636()
    {
        const string verifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";

        Assert.Equal("E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM", PkceChallenge.For(verifier));
        Assert.True(PkceChallenge.Matches("E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM", verifier));
        Assert.False(PkceChallenge.Matches("E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cX", verifier));
        Assert.False(PkceChallenge.Matches("short", verifier));
    }

    [Fact]
    public void PkceChallenge_HashesCodesStablyAndRejectsNulls()
    {
        Assert.Equal(PkceChallenge.HashCode("abc"), PkceChallenge.HashCode("abc"));
        Assert.NotEqual(PkceChallenge.HashCode("abc"), PkceChallenge.HashCode("abd"));
        Assert.Equal(64, PkceChallenge.HashCode("abc").Length);
        _ = Assert.Throws<ArgumentNullException>(() => PkceChallenge.For(null!));
        _ = Assert.Throws<ArgumentNullException>(() => PkceChallenge.Matches(null!, "x"));
        _ = Assert.Throws<ArgumentNullException>(() => PkceChallenge.HashCode(null!));
    }

    [Theory]
    [InlineData("1.0.0", "1.0.0", false)]
    [InlineData("0.9.9", "1.0.0", true)]
    [InlineData("1.0", "1.0.1", true)]
    [InlineData("1.2.0", "1.1.9", false)]
    [InlineData("2.0.0-beta", "1.9.9", false)]
    [InlineData("abc", "0.0.1", true)]
    [InlineData("1.0.0+5", "1.0.0", false)]
    public void MobileVersion_ComparesDottedVersions(string version, string minimum, bool older) =>
        Assert.Equal(older, MobileVersion.IsOlder(version, minimum));

    [Fact]
    public void MobileVersion_RejectsNulls()
    {
        _ = Assert.Throws<ArgumentNullException>(() => MobileVersion.IsOlder(null!, "1"));
        _ = Assert.Throws<ArgumentNullException>(() => MobileVersion.IsOlder("1", null!));
    }

    [Fact]
    public void Catalogues_DescribeTheWorkspacesTheModulesAndTheSyncEntities()
    {
        Assert.Contains("executive", MobileWorkspaces.Roles.Keys);
        Assert.Contains("approvals_inbox", MobileWorkspaces.Modules[MobileWorkspaces.Manager]);
        Assert.Contains("payslips", MobileWorkspaces.Modules[MobileWorkspaces.Employee]);
        Assert.Equal(5, MobileWorkspaces.SupportedLocales.Count);
        Assert.Equal(10, MobileSyncEntities.Names.Count);
        Assert.Contains("payslip_documents", MobileSyncEntities.Names);
        Assert.Equal("mobile", MobileModule.Name);
        Assert.Equal(120, new MobileOptions().PkceCodeTtlSeconds);
        Assert.Equal(200, new MobileOptions().SyncPageSize);
        Assert.Equal("1.0.0", new MobileOptions().MinAppVersion);
        Assert.Null(new MobileOptions().PayslipDirectory);
        Assert.Empty(MobileAttendance.Empty.WorkSites);
        Assert.Empty(MobileAttendance.Empty.UpcomingShifts);
        Assert.Null(MobileAttendance.Empty.OpenEntry);
    }

    [Fact]
    public void AddMobile_RegistersTheServices()
    {
        var services = new ServiceCollection();

        _ = services.AddMobile();

        Assert.Contains(services, d => d.ServiceType == typeof(DeviceSessionService));
        Assert.Contains(services, d => d.ServiceType == typeof(CurrentDeviceResolver));
        Assert.Contains(services, d => d.ServiceType == typeof(MobileDeviceGate));
        Assert.Contains(services, d => d.ServiceType == typeof(MobilePushService));
        _ = Assert.Throws<ArgumentNullException>(() => MobileRegistration.AddMobile(null!));
    }

    [Fact]
    public void PreconditionRequired_CarriesItsCodeAndMessage()
    {
        var plain = new PreconditionRequiredException();
        var message = new PreconditionRequiredException("needed");
        var inner = new PreconditionRequiredException("needed", new InvalidOperationException());
        var coded = new PreconditionRequiredException("device_not_registered", "register", new Dictionary<string, object?>(StringComparer.Ordinal) { ["a"] = 1 });

        Assert.Equal("precondition_required", plain.Code);
        Assert.Equal("needed", message.Message);
        Assert.IsType<InvalidOperationException>(inner.InnerException);
        Assert.Equal("device_not_registered", coded.Code);
        Assert.Equal(1, coded.Parameters["a"]);
    }

    [Fact]
    public async Task PushService_ReachesTheActiveDevicesWithATokenOfTheUser()
    {
        _ = _h.AddDevice(deviceId: "ios", configure: d => (d.Platform, d.PushToken, d.PushProvider) = (MobilePlatforms.Ios, "token-ios", PushProviders.Apns));
        _ = _h.AddDevice(deviceId: "android", configure: d => d.PushToken = "token-android");
        _ = _h.AddDevice(deviceId: "revoked", configure: d => (d.PushToken, d.IsRevoked) = ("token-revoked", true));
        _ = _h.AddDevice(deviceId: "silent");
        _ = _h.AddDevice(userId: Guid.NewGuid(), deviceId: "stranger", configure: d => d.PushToken = "token-stranger");
        var message = new MobilePushMessage("Title", "Body", new Dictionary<string, string>(StringComparer.Ordinal) { ["type"] = "x" });

        var sent = await _h.Push.SendToUserAsync(_h.UserId, message, default);

        Assert.Equal(2, sent);
        Assert.Equal(["token-android", "token-ios"], _h.Pushes.Select(p => p.Token).Order(StringComparer.Ordinal));
        Assert.Contains(_h.Pushes, p => string.Equals(p.Provider, PushProviders.Apns, StringComparison.Ordinal) && string.Equals(p.Token, "token-ios", StringComparison.Ordinal));
        Assert.Contains(_h.Pushes, p => string.Equals(p.Provider, PushProviders.Fcm, StringComparison.Ordinal) && string.Equals(p.Token, "token-android", StringComparison.Ordinal));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _h.Push.SendToUserAsync(_h.UserId, null!, default));
    }

    [Fact]
    public async Task PushService_CountsOnlyTheMessagesTheGatewayAccepted()
    {
        _ = _h.AddDevice(configure: d => d.PushToken = "t");
        _h.PushGateway.Setup(g => g.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<MobilePushMessage>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var sent = await _h.Push.SendToUserAsync(_h.UserId, new MobilePushMessage("t", "b", new Dictionary<string, string>(StringComparer.Ordinal)), default);

        Assert.Equal(0, sent);
    }

    [Fact]
    public async Task PushService_SendsTheWipeAsASilentMessageAndSkipsDevicesWithoutAToken()
    {
        var reachable = _h.AddDevice(deviceId: "phone", configure: d => d.PushToken = "tok");
        var mute = _h.AddDevice(deviceId: "mute");

        Assert.True(await _h.Push.SendWipeAsync(reachable, default));
        Assert.False(await _h.Push.SendWipeAsync(mute, default));

        var (provider, token, message) = Assert.Single(_h.Pushes);
        Assert.Equal(PushProviders.Fcm, provider);
        Assert.Equal("tok", token);
        Assert.True(message.Silent);
        Assert.Equal("wipe_cache", message.Data["type"]);
        Assert.Equal("phone", message.Data["device_id"]);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _h.Push.SendWipeAsync(null!, default));
    }

    [Fact]
    public async Task DeviceGate_ReportsNothingForASessionWithoutADevice() =>
        Assert.Null(await _h.Gate.CheckAsync(Guid.NewGuid(), default));

    [Fact]
    public async Task DeviceGate_RefusesARevokedDeviceAndTellsWhetherTheWipeIsDue()
    {
        var session = Guid.NewGuid();
        var device = _h.AddDevice(configure: d => d.UserSessionId = session);
        device.Revoke(MobileHarness.Now, "lost_or_stolen");

        var pending = await _h.Gate.CheckAsync(session, default);
        device.WipeAcknowledgedAt = MobileHarness.Now;
        var done = await _h.Gate.CheckAsync(session, default);

        Assert.Equal(new MobileDeviceStanding(IsRevoked: true, NeedsWipe: true), pending);
        Assert.Equal(new MobileDeviceStanding(IsRevoked: true, NeedsWipe: false), done);
        Assert.Equal(0, _h.Saves);
    }

    [Fact]
    public async Task DeviceGate_RefreshesTheActivityOnlyWhenItGotStale()
    {
        var session = Guid.NewGuid();
        var device = _h.AddDevice(configure: d => (d.UserSessionId, d.LastActiveAt) = (session, MobileHarness.Now.AddSeconds(-30)));

        var fresh = await _h.Gate.CheckAsync(session, default);
        device.LastActiveAt = MobileHarness.Now.AddMinutes(-5);
        var stale = await _h.Gate.CheckAsync(session, default);
        device.LastActiveAt = null;
        _ = await _h.Gate.CheckAsync(session, default);

        Assert.Equal(new MobileDeviceStanding(IsRevoked: false, NeedsWipe: false), fresh);
        Assert.Equal(fresh, stale);
        Assert.Equal(MobileHarness.Now, device.LastActiveAt);
        Assert.Equal(2, _h.Saves);
    }

    [Fact]
    public async Task DeviceGate_DoesNotTouchADeviceOfAnotherCompany()
    {
        var session = Guid.NewGuid();
        var device = _h.AddDevice(configure: d => (d.UserSessionId, d.LastActiveAt) = (session, MobileHarness.Now.AddHours(-1)));
        device.AssignTenant(Guid.NewGuid());

        var standing = await _h.Gate.CheckAsync(session, default);

        Assert.Equal(new MobileDeviceStanding(IsRevoked: false, NeedsWipe: false), standing);
        Assert.Equal(0, _h.Saves);
        Assert.Equal(MobileHarness.Now.AddHours(-1), device.LastActiveAt);
    }
}
