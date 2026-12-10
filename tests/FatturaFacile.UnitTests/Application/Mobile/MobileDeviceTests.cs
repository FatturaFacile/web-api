// <copyright file="MobileDeviceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable SA1202, SA1204 // Tests read top-down after the shared helpers.

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobileDeviceTests
{
    private readonly MobileHarness _h = new();

    private static RegisterDeviceCommand Registration(string deviceId = "device-1", string platform = MobilePlatforms.Android, string? pushToken = null, string? provider = null, bool? biometric = null, string? name = "Pixel", string? version = "1.2.0") =>
        new(deviceId, name, platform, version, biometric, pushToken, provider);

    [Fact]
    public async Task Register_CreatesTheDeviceBoundToTheSessionOfTheToken()
    {
        var session = Guid.NewGuid();
        _h.UseSession(session);
        var handler = new RegisterDeviceCommandHandler(_h.DeviceSessions, _h.CurrentUser.Object, _h.CurrentDevice.Object, _h.UnitOfWork.Object);

        var dto = await handler.Handle(Registration(pushToken: "tok", biometric: true), default);

        var device = Assert.Single(_h.Devices.Added);
        Assert.Equal(device.Id, dto.Id);
        Assert.Equal(_h.UserId, device.UserId);
        Assert.Equal(session, device.UserSessionId);
        Assert.Equal("Pixel", dto.DeviceName);
        Assert.Equal(PushProviders.Fcm, dto.PushProvider);
        Assert.True(dto.BiometricEnrolled);
        Assert.Equal(MobileHarness.Now, device.LastActiveAt);
        Assert.Equal(1, _h.Saves);
    }

    [Fact]
    public async Task Register_ChoosesApnsForIosWhenTheAppNamesNoProvider()
    {
        _h.UseSession(null);
        var handler = new RegisterDeviceCommandHandler(_h.DeviceSessions, _h.CurrentUser.Object, _h.CurrentDevice.Object, _h.UnitOfWork.Object);

        var dto = await handler.Handle(Registration(platform: MobilePlatforms.Ios, pushToken: "tok"), default);
        var named = await handler.Handle(Registration(deviceId: "d2", platform: MobilePlatforms.Ios, pushToken: "tok", provider: PushProviders.Fcm), default);

        Assert.Equal(PushProviders.Apns, dto.PushProvider);
        Assert.Equal(PushProviders.Fcm, named.PushProvider);
        Assert.Null(_h.Devices.Added[0].UserSessionId);
    }

    [Fact]
    public async Task Register_UpdatesTheKnownDeviceKeepsWhatTheAppDidNotSendAndLiftsARevocation()
    {
        var existing = _h.AddDevice(configure: d => (d.DeviceName, d.AppVersion, d.BiometricEnrolled, d.PushToken, d.PushProvider) = ("Old name", "1.0.0", true, "old", PushProviders.Fcm));
        existing.Revoke(MobileHarness.Now.AddDays(-1), "lost_or_stolen");
        _h.UseSession(Guid.NewGuid());
        var handler = new RegisterDeviceCommandHandler(_h.DeviceSessions, _h.CurrentUser.Object, _h.CurrentDevice.Object, _h.UnitOfWork.Object);

        var dto = await handler.Handle(Registration(biometric: null, name: null, version: null), default);

        Assert.Empty(_h.Devices.Added);
        Assert.Same(existing, Assert.Single(_h.Devices.Updated));
        Assert.Equal("Old name", dto.DeviceName);
        Assert.Equal("1.0.0", dto.AppVersion);
        Assert.True(dto.BiometricEnrolled);
        Assert.False(dto.IsRevoked);
        Assert.Null(dto.WipeRequestedAt);
        Assert.Equal("old", existing.PushToken);
    }

    [Fact]
    public async Task Register_RequiresASignedInUser()
    {
        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);
        var handler = new RegisterDeviceCommandHandler(_h.DeviceSessions, _h.CurrentUser.Object, _h.CurrentDevice.Object, _h.UnitOfWork.Object);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(Registration(), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _h.DeviceSessions.RegisterAsync(_h.UserId, null!, null, default));
    }

    [Fact]
    public async Task ListMine_ReturnsTheDevicesOfTheUserTheMostRecentlyActiveFirst()
    {
        var older = _h.AddDevice(deviceId: "older", configure: d => d.LastActiveAt = MobileHarness.Now.AddDays(-2));
        var newer = _h.AddDevice(deviceId: "newer", configure: d => d.LastActiveAt = MobileHarness.Now);
        _ = _h.AddDevice(userId: Guid.NewGuid(), deviceId: "other");
        var handler = new ListMyDevicesQueryHandler(_h.Devices, _h.CurrentUser.Object);

        var devices = await handler.Handle(new ListMyDevicesQuery(), default);

        Assert.Equal([newer.Id, older.Id], devices.Select(d => d.Id));
        Assert.All(devices, d => Assert.Null(d.User));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task ListMine_RequiresASignedInUser()
    {
        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => new ListMyDevicesQueryHandler(_h.Devices, _h.CurrentUser.Object).Handle(new ListMyDevicesQuery(), default));
    }

    [Fact]
    public async Task ListTenant_ShowsTheOwnersAndFiltersByUser()
    {
        var colleague = _h.AddUser("Carla Colleague");
        _ = _h.AddDevice(deviceId: "mine");
        _ = _h.AddDevice(userId: colleague.Id, deviceId: "hers");
        _ = _h.AddDevice(userId: Guid.NewGuid(), deviceId: "unknown-owner");
        var handler = new ListTenantDevicesQueryHandler(_h.Devices, _h.Users.Object, _h.Grid);

        var all = await handler.Handle(new ListTenantDevicesQuery(new GridRequest(), null), default);
        var hers = await handler.Handle(new ListTenantDevicesQuery(new GridRequest(), colleague.Id.ToString()), default);

        Assert.Equal(3, all.Page!.Items.Count);
        Assert.Equal("Olivia Owner", all.Page.Items.Single(d => string.Equals(d.DeviceId, "mine", StringComparison.Ordinal)).User!.Name);
        Assert.Null(all.Page.Items.Single(d => string.Equals(d.DeviceId, "unknown-owner", StringComparison.Ordinal)).User);
        var only = Assert.Single(hers.Page!.Items);
        Assert.Equal("hers", only.DeviceId);
        Assert.Equal(colleague.Email, only.User!.Email);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task ListTenant_AnswersTheDistinctValuesOfAColumn()
    {
        _ = _h.AddDevice(deviceId: "a");
        _ = _h.AddDevice(deviceId: "b", configure: d => d.Platform = MobilePlatforms.Ios);
        var handler = new ListTenantDevicesQueryHandler(_h.Devices, _h.Users.Object, _h.Grid);
        var request = new GridRequest { ValuesColumn = "platform" };

        var result = await handler.Handle(new ListTenantDevicesQuery(request, null), default);

        Assert.True(result.IsValues);
    }

    [Fact]
    public async Task Biometric_UpdatesTheCurrentDevice()
    {
        var device = _h.AddDevice();
        _h.UseSession(null, "device-1");
        var handler = new UpdateBiometricCommandHandler(_h.Resolver, _h.Devices, _h.UnitOfWork.Object);

        var dto = await handler.Handle(new UpdateBiometricCommand(true), default);

        Assert.True(device.BiometricEnrolled);
        Assert.True(dto.BiometricEnrolled);
        Assert.Equal(1, _h.Saves);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Biometric_NeedsARegisteredDevice()
    {
        _h.UseSession(null, "unknown");
        var handler = new UpdateBiometricCommandHandler(_h.Resolver, _h.Devices, _h.UnitOfWork.Object);

        var error = await Assert.ThrowsAsync<PreconditionRequiredException>(() => handler.Handle(new UpdateBiometricCommand(true), default));

        Assert.Equal(CurrentDeviceResolver.DeviceNotRegisteredCode, error.Code);
        Assert.Equal(0, _h.Saves);
    }

    [Fact]
    public async Task PushToken_StoresTheTokenTheProviderAndTheVersion()
    {
        var device = _h.AddDevice(configure: d => (d.Platform, d.AppVersion, d.LastActiveAt) = (MobilePlatforms.Ios, "1.0.0", MobileHarness.Now.AddDays(-1)));
        _h.UseSession(null, "device-1");
        var handler = new UpdatePushTokenCommandHandler(_h.Resolver, _h.Devices, _h.Clock.Object, _h.UnitOfWork.Object);

        var defaulted = await handler.Handle(new UpdatePushTokenCommand("t1", null, null), default);
        var named = await handler.Handle(new UpdatePushTokenCommand("t2", PushProviders.Fcm, "2.0.0"), default);

        Assert.Equal(PushProviders.Apns, defaulted.PushProvider);
        Assert.Equal("1.0.0", defaulted.AppVersion);
        Assert.Equal("t2", device.PushToken);
        Assert.Equal(PushProviders.Fcm, named.PushProvider);
        Assert.Equal("2.0.0", device.AppVersion);
        Assert.Equal(MobileHarness.Now, device.LastActiveAt);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task PushToken_NeedsARegisteredDevice()
    {
        _h.UseSession(null, null);
        var handler = new UpdatePushTokenCommandHandler(_h.Resolver, _h.Devices, _h.Clock.Object, _h.UnitOfWork.Object);

        _ = await Assert.ThrowsAsync<PreconditionRequiredException>(() => handler.Handle(new UpdatePushTokenCommand("t", null, null), default));
    }

    [Fact]
    public async Task Manifest_IsEmptyWithoutADeviceAndListsTheEntitiesOfTheDevice()
    {
        var device = _h.AddDevice();
        _ = _h.AddDevice(deviceId: "other");
        _h.Manifests.Items.Add(new MobileOfflineCacheManifest { MobileDeviceSessionId = device.Id, EntityName = "products", RecordCount = 3 });
        _h.Manifests.Items.Add(new MobileOfflineCacheManifest { MobileDeviceSessionId = device.Id, EntityName = "contacts", RecordCount = 5, StorageBytes = 10 });
        _h.Manifests.Items.Add(new MobileOfflineCacheManifest { MobileDeviceSessionId = Guid.NewGuid(), EntityName = "foreign" });
        var handler = new GetManifestQueryHandler(_h.Resolver, _h.Manifests);

        _h.UseSession(null, "missing");
        var none = await handler.Handle(new GetManifestQuery(), default);
        _h.UseSession(null, "device-1");
        var rows = await handler.Handle(new GetManifestQuery(), default);

        Assert.Empty(none);
        Assert.Equal(["contacts", "products"], rows.Select(r => r.EntityName));
        Assert.Equal(10, rows[0].StorageBytes);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task UpdateManifest_CreatesAndUpdatesOneRowPerEntity()
    {
        var device = _h.AddDevice();
        _h.UseSession(null, "device-1");
        var syncedAt = MobileHarness.Now.AddHours(-3);
        _h.Manifests.Items.Add(new MobileOfflineCacheManifest { MobileDeviceSessionId = device.Id, EntityName = "products", RecordCount = 1, LastSyncedAt = syncedAt.AddDays(-1) });
        var handler = new UpdateManifestCommandHandler(_h.Resolver, _h.Manifests, _h.Clock.Object, _h.UnitOfWork.Object);

        var rows = await handler.Handle(
            new UpdateManifestCommand([
                new ManifestEntryInput("products", syncedAt, 10, 1000),
                new ManifestEntryInput("contacts", null, 2, 20),
                new ManifestEntryInput("contacts", null, 4, 40),
            ]),
            default);

        Assert.Equal(["contacts", "products"], rows.Select(r => r.EntityName));
        var products = rows.Single(r => string.Equals(r.EntityName, "products", StringComparison.Ordinal));
        Assert.Equal(10, products.RecordCount);
        Assert.Equal(syncedAt, products.LastSyncedAt);
        var contacts = rows.Single(r => string.Equals(r.EntityName, "contacts", StringComparison.Ordinal));
        Assert.Equal(4, contacts.RecordCount);
        Assert.Equal(40, contacts.StorageBytes);
        Assert.Equal(MobileHarness.Now, contacts.LastSyncedAt);
        Assert.Single(_h.Manifests.Added);
        Assert.Equal(_h.TenantId, _h.Manifests.Added[0].TenantId);
        Assert.Equal(1, _h.Saves);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task UpdateManifest_NeedsARegisteredDevice()
    {
        _h.UseSession(null, null);
        var handler = new UpdateManifestCommandHandler(_h.Resolver, _h.Manifests, _h.Clock.Object, _h.UnitOfWork.Object);

        _ = await Assert.ThrowsAsync<PreconditionRequiredException>(() => handler.Handle(new UpdateManifestCommand([new ManifestEntryInput("products", null, 1, 1)]), default));
    }

    [Fact]
    public async Task WipeAck_ClosesTheSessionAndDropsTheManifests()
    {
        var session = _h.AddSession();
        var device = _h.AddDevice(configure: d => d.UserSessionId = session.Id);
        device.Revoke(MobileHarness.Now.AddHours(-1), "lost_or_stolen");
        _h.Manifests.Items.Add(new MobileOfflineCacheManifest { MobileDeviceSessionId = device.Id, EntityName = "products" });
        _h.UseSession(session.Id);
        var handler = new AcknowledgeWipeCommandHandler(_h.Resolver, _h.DeviceSessions, _h.UnitOfWork.Object);

        var done = await handler.Handle(new AcknowledgeWipeCommand(), default);

        Assert.True(done);
        Assert.Equal(MobileHarness.Now, device.WipeAcknowledgedAt);
        Assert.False(device.NeedsWipe);
        Assert.True(session.IsRevoked);
        Assert.Empty(_h.Manifests.Items);
        Assert.Equal(1, _h.Saves);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task WipeAck_ToleratesADeviceWhoseSessionIsGone()
    {
        var device = _h.AddDevice(configure: d => d.UserSessionId = Guid.NewGuid());
        _h.UseSession(null, device.DeviceId);

        var done = await new AcknowledgeWipeCommandHandler(_h.Resolver, _h.DeviceSessions, _h.UnitOfWork.Object).Handle(new AcknowledgeWipeCommand(), default);

        Assert.True(done);
        Assert.Equal(MobileHarness.Now, device.WipeAcknowledgedAt);
    }

    [Fact]
    public async Task WipeAck_OfAnUnknownDeviceIsA404()
    {
        _h.UseSession(null, "unknown");

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => new AcknowledgeWipeCommandHandler(_h.Resolver, _h.DeviceSessions, _h.UnitOfWork.Object).Handle(new AcknowledgeWipeCommand(), default));

        Assert.Equal(AcknowledgeWipeCommandHandler.UnknownDeviceCode, error.Code);
    }

    [Fact]
    public async Task Revoke_LetsTheOwnerReportALostPhoneAndPushesTheWipe()
    {
        var device = _h.AddDevice(configure: d => d.PushToken = "tok");
        var handler = RevokeHandler();

        var dto = await handler.Handle(new RevokeDeviceCommand(device.Id), default);

        Assert.True(dto.IsRevoked);
        Assert.Equal(DeviceSessionService.LostOrStolen, dto.RevokeReason);
        Assert.True(device.NeedsWipe);
        Assert.Equal("wipe_cache", Assert.Single(_h.Pushes).Message.Data["type"]);
        Assert.Equal(1, _h.Saves);
        _h.ModuleGate.Verify(g => g.AllowsAsync(It.IsAny<Guid?>(), It.IsAny<Guid?>(), It.IsAny<string>(), It.IsAny<ModuleAccessLevel>(), It.IsAny<CancellationToken>()), Times.Never);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Revoke_LetsAnAdministratorRevokeTheDeviceOfAColleague()
    {
        var colleague = _h.AddUser("Carla Colleague");
        var device = _h.AddDevice(userId: colleague.Id);
        _h.ModuleGate.Setup(g => g.AllowsAsync(_h.UserId, _h.TenantId, MobileModule.DevicesAdmin, ModuleAccessLevel.Write, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var dto = await RevokeHandler().Handle(new RevokeDeviceCommand(device.Id), default);

        Assert.Equal(DeviceSessionService.AdminRevoked, dto.RevokeReason);
        Assert.Empty(_h.Pushes);
    }

    [Fact]
    public async Task Revoke_RefusesAMemberToRevokeTheDeviceOfAColleague()
    {
        var device = _h.AddDevice(userId: Guid.NewGuid());
        _h.ModuleGate.Setup(g => g.AllowsAsync(It.IsAny<Guid?>(), It.IsAny<Guid?>(), It.IsAny<string>(), It.IsAny<ModuleAccessLevel>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => RevokeHandler().Handle(new RevokeDeviceCommand(device.Id), default));

        Assert.False(device.IsRevoked);
        Assert.Equal(0, _h.Saves);
    }

    [Fact]
    public async Task Revoke_OfAnUnknownDeviceIsA404AndNeedsASignedInUser()
    {
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => RevokeHandler().Handle(new RevokeDeviceCommand(Guid.NewGuid()), default));

        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => RevokeHandler().Handle(new RevokeDeviceCommand(Guid.NewGuid()), default));
    }

    [Fact]
    public async Task Resolver_PrefersTheSessionOfTheTokenToTheHeader()
    {
        var session = Guid.NewGuid();
        var bound = _h.AddDevice(deviceId: "bound", configure: d => d.UserSessionId = session);
        var named = _h.AddDevice(deviceId: "named");

        _h.UseSession(session, "named");
        var bySession = await _h.Resolver.FindAsync(default);
        _h.UseSession(Guid.NewGuid(), "named");
        var byHeader = await _h.Resolver.FindAsync(default);
        _h.UseSession(null, null);
        var none = await _h.Resolver.FindAsync(default);
        _h.UseSession(null, "  ");
        var blank = await _h.Resolver.FindAsync(default);

        Assert.Same(bound, bySession);
        Assert.Same(named, byHeader);
        Assert.Null(none);
        Assert.Null(blank);
    }

    [Fact]
    public async Task Resolver_NeverFindsTheDeviceOfAnotherUserOrAnonymousCallers()
    {
        var stranger = _h.AddDevice(userId: Guid.NewGuid(), deviceId: "stranger");
        _h.UseSession(null, stranger.DeviceId);

        Assert.Null(await _h.Resolver.FindAsync(default));

        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);
        Assert.Null(await _h.Resolver.FindAsync(default));
        _ = await Assert.ThrowsAsync<PreconditionRequiredException>(() => _h.Resolver.RequireAsync("register first", default));
    }

    [Fact]
    public async Task RevokeAndAcknowledge_RejectNullDevices()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _h.DeviceSessions.RevokeAsync(null!, "x", default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _h.DeviceSessions.AcknowledgeWipeAsync(null!, default));
        _ = Assert.Throws<ArgumentNullException>(() => MobileDeviceDto.From(null!));
        _ = Assert.Throws<ArgumentNullException>(() => ManifestEntryDto.From(null!));
    }

    private RevokeDeviceCommandHandler RevokeHandler() =>
        new(_h.Devices, _h.DeviceSessions, _h.ModuleGate.Object, _h.CurrentUser.Object, _h.TenantProvider.Object, _h.UnitOfWork.Object);
}
