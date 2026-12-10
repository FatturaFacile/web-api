// <copyright file="MobileHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.Mobile.Sync;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The mobile app over in-memory stores, on Monday 15 June 2026 at 09:00 UTC, for a Swiss company and its owner.
/// </summary>
public sealed class MobileHarness
{
    public MobileHarness()
    {
        Company = new Tenant("Acme", "Acme SA", "CH", "CHF");
        Clock.SetupGet(c => c.UtcNow).Returns(Now);
        TenantProvider.SetupGet(t => t.TenantId).Returns(Company.Id);
        CurrentUser.SetupGet(u => u.UserId).Returns(UserId);
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Callback(() => Saves++).ReturnsAsync(1);
        Users.Setup(u => u.FindAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => UserInfos.TryGetValue(id, out var info) ? info : null);
        PushGateway.Setup(g => g.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<MobilePushMessage>(), It.IsAny<CancellationToken>()))
            .Callback((string provider, string token, MobilePushMessage message, CancellationToken _) => Pushes.Add((provider, token, message)))
            .ReturnsAsync(true);
        Approvals.Setup(a => a.CountPendingAsync(It.IsAny<Guid>(), It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>())).ReturnsAsync(0);
        Attendance.Setup(a => a.ReadAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(MobileAttendance.Empty);
        Translator.Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<FatturaFacile.Domain.ValueObjects.LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string key, FatturaFacile.Domain.ValueObjects.LocaleCode? locale, IReadOnlyDictionary<string, object?>? _, CancellationToken _) => key + "@" + locale?.Value);
        UserInfos[UserId] = new UserInfo { Id = UserId, Name = "Olivia Owner", Email = "olivia@example.test", Locale = "it-CH", IsActive = true };
        Tenants = new InMemoryRepository<Tenant>(Company);
        Memberships.Items.Add(new TenantMembership(Company.Id, UserId, TenantRoles.Owner));
        Push = new MobilePushService(Devices, PushGateway.Object);
        DeviceSessions = new DeviceSessionService(Devices, Manifests, Sessions, Push, Clock.Object);
        Resolver = new CurrentDeviceResolver(Devices, CurrentDevice.Object, CurrentUser.Object);
        Gate = new MobileDeviceGate(new InMemoryCrossTenantReader<MobileDeviceSession>(Devices), Devices, TenantProvider.Object, Clock.Object, UnitOfWork.Object);
        Grid = new GridQuery(new FakeQueryExecutor());
    }

    public static DateTime Now { get; } = new(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc);

    public Tenant Company { get; }

    public Guid TenantId => Company.Id;

    public Guid UserId { get; } = Guid.CreateVersion7();

    public int Saves { get; private set; }

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<ITenantProvider> TenantProvider { get; } = new();

    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    public Mock<ICurrentDevice> CurrentDevice { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IUserDirectory> Users { get; } = new();

    public Mock<IMobilePushGateway> PushGateway { get; } = new();

    public Mock<IMobileApprovalGateway> Approvals { get; } = new();

    public Mock<IMobileAttendanceSource> Attendance { get; } = new();

    public Mock<IPayslipFileStore> Files { get; } = new();

    public Mock<ITranslator> Translator { get; } = new();

    public Mock<IModuleAccessGate> ModuleGate { get; } = new();

    public IDictionary<Guid, UserInfo> UserInfos { get; } = new Dictionary<Guid, UserInfo>();

    public IList<(string Provider, string Token, MobilePushMessage Message)> Pushes { get; } = [];

    public InMemoryRepository<Tenant> Tenants { get; }

    public InMemoryRepository<TenantMembership> Memberships { get; } = new();

    public InMemoryRepository<MobileDeviceSession> Devices { get; } = new();

    public InMemoryRepository<MobileOfflineCacheManifest> Manifests { get; } = new();

    public InMemoryRepository<PayslipDocument> Documents { get; } = new();

    public InMemoryRepository<WorkSite> Sites { get; } = new();

    public InMemoryRepository<EmployeeShift> Shifts { get; } = new();

    public Mock<IMobileSyncReader> SyncReader { get; } = new();

    public InMemoryRepository<UserSession> Sessions { get; } = new();

    public MobilePushService Push { get; }

    public DeviceSessionService DeviceSessions { get; }

    public CurrentDeviceResolver Resolver { get; }

    public MobileDeviceGate Gate { get; }

    public IGridQuery Grid { get; }

    public IOptions<MobileOptions> Options { get; } = Microsoft.Extensions.Options.Options.Create(new MobileOptions());

    public MobileDeviceSession AddDevice(Guid? userId = null, string deviceId = "device-1", Action<MobileDeviceSession>? configure = null)
    {
        var device = new MobileDeviceSession { UserId = userId ?? UserId, DeviceId = deviceId, Platform = MobilePlatforms.Android, LastActiveAt = Now };
        configure?.Invoke(device);
        device.AssignTenant(TenantId);
        Devices.Items.Add(device);
        return device;
    }

    public UserSession AddSession(Guid? userId = null)
    {
        var session = new UserSession(userId ?? UserId, SessionKinds.Token, Now);
        Sessions.Items.Add(session);
        return session;
    }

    public UserInfo AddUser(string name, string locale = "en", bool isActive = true, string role = TenantRoles.Member)
    {
        var id = Guid.CreateVersion7();
        var info = new UserInfo { Id = id, Name = name, Email = name.Replace(' ', '.').ToLowerInvariant() + "@example.test", Locale = locale, IsActive = isActive };
        UserInfos[id] = info;
        Memberships.Items.Add(new TenantMembership(TenantId, id, role));
        return info;
    }

    public void SignInAs(Guid userId) => CurrentUser.SetupGet(u => u.UserId).Returns(userId);

    public void UseSession(Guid? sessionId, string? deviceId = null)
    {
        CurrentDevice.SetupGet(d => d.UserSessionId).Returns(sessionId);
        CurrentDevice.SetupGet(d => d.DeviceId).Returns(deviceId);
        CurrentDevice.SetupGet(d => d.IpAddress).Returns("203.0.113.9");
    }
}
