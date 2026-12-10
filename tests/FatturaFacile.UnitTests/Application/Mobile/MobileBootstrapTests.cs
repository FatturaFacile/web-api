// <copyright file="MobileBootstrapTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable SA1202, SA1204 // Tests read top-down after the shared helpers.

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Bootstrap;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobileBootstrapTests
{
    private readonly MobileHarness _h = new();

    private GetBootstrapQueryHandler Handler() =>
        new(_h.Users.Object, _h.Tenants, _h.Memberships, _h.Documents, _h.Manifests, _h.Resolver, _h.Approvals.Object, _h.Attendance.Object, _h.CurrentUser.Object, _h.TenantProvider.Object, _h.Clock.Object, _h.Options);

    private static IReadOnlyDictionary<string, object?> Section(IReadOnlyDictionary<string, object?> payload, string name) =>
        (IReadOnlyDictionary<string, object?>)payload[name]!;

    [Fact]
    public async Task Owner_SeesEveryWorkspaceAndTheirModules()
    {
        var payload = await Handler().Handle(new GetBootstrapQuery(), default);

        var workspaces = (IReadOnlyList<string>)payload["workspaces"]!;
        Assert.Equal(["employee", "executive", "manager", "warehouse", "field_technician", "sales_agent"], workspaces);
        var modules = (IReadOnlyList<string>)payload["modules"]!;
        Assert.Contains("kpi_dashboard", modules);
        Assert.Contains("barcode_scanner", modules);
        Assert.Equal(modules.Count, modules.Distinct(StringComparer.Ordinal).Count());
        var user = Section(payload, "user");
        Assert.Equal(_h.UserId, user["id"]);
        Assert.Equal(new[] { "owner" }, (IEnumerable<string>)user["roles"]!);
        var company = Section(payload, "tenant");
        Assert.Equal("Acme", company["name"]);
        Assert.Equal("CH", company["country"]);
        Assert.Equal("CHF", company["default_currency"]);
        Assert.Equal(MobileWorkspaces.SupportedLocales, payload["locales"]);
        Assert.Equal(MobileHarness.Now.ToString("O", System.Globalization.CultureInfo.InvariantCulture), payload["server_time"]);
    }

    [Fact]
    public async Task Member_OnlyGetsTheEmployeeWorkspace()
    {
        var member = _h.AddUser("Mia Member", role: TenantRoles.Member);
        _h.SignInAs(member.Id);

        var payload = await Handler().Handle(new GetBootstrapQuery(), default);

        Assert.Equal(["employee"], (IReadOnlyList<string>)payload["workspaces"]!);
        Assert.Equal(MobileWorkspaces.Modules[MobileWorkspaces.Employee], (IReadOnlyList<string>)payload["modules"]!);
        Assert.Null(payload["device"]);
    }

    [Theory]
    [InlineData("warehouse", "warehouse")]
    [InlineData("magazziniere", "warehouse")]
    [InlineData("tecnico", "field_technician")]
    [InlineData("agente", "sales_agent")]
    [InlineData("hr", "manager")]
    [InlineData("cfo", "executive")]
    public async Task ARoleOpensItsWorkspace(string role, string workspace)
    {
        var user = _h.AddUser("Rita Role", role: role);
        _h.SignInAs(user.Id);

        var payload = await Handler().Handle(new GetBootstrapQuery(), default);

        Assert.Equal(["employee", workspace], (IReadOnlyList<string>)payload["workspaces"]!);
    }

    [Fact]
    public async Task PendingApprovals_OpenTheManagerWorkspaceAndFeedTheBadge()
    {
        var member = _h.AddUser("Mia Member");
        _h.SignInAs(member.Id);
        _h.Approvals.Setup(a => a.CountPendingAsync(member.Id, It.Is<IReadOnlyCollection<string>>(r => r.Contains("member")), It.IsAny<CancellationToken>())).ReturnsAsync(3);

        var payload = await Handler().Handle(new GetBootstrapQuery(), default);

        Assert.Equal(["employee", "manager"], (IReadOnlyList<string>)payload["workspaces"]!);
        Assert.Equal(3, Section(payload, "badges")["pending_approvals"]);
    }

    [Fact]
    public async Task PendingApprovals_DoNotDuplicateTheManagerWorkspace()
    {
        var manager = _h.AddUser("Max Manager", role: "manager");
        _h.SignInAs(manager.Id);
        _h.Approvals.Setup(a => a.CountPendingAsync(manager.Id, It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>())).ReturnsAsync(2);

        var payload = await Handler().Handle(new GetBootstrapQuery(), default);

        Assert.Equal(["employee", "manager"], (IReadOnlyList<string>)payload["workspaces"]!);
    }

    [Fact]
    public async Task ATokenWithoutMembershipHasNoRolesButStillGetsTheEmployeeWorkspace()
    {
        var outsider = Guid.NewGuid();
        _h.UserInfos[outsider] = new FatturaFacile.Application.Platform.Access.UserInfo { Id = outsider, Name = "Otto Outsider", Email = "otto@example.test", Locale = "de-CH", IsActive = true };
        _h.SignInAs(outsider);

        var payload = await Handler().Handle(new GetBootstrapQuery(), default);

        Assert.Equal(["employee"], (IReadOnlyList<string>)payload["workspaces"]!);
        Assert.Empty((IEnumerable<string>)Section(payload, "user")["roles"]!);
    }

    [Fact]
    public async Task Device_IsDescribedWithItsManifestAndTheUpdateFlag()
    {
        var device = _h.AddDevice(configure: d => (d.AppVersion, d.BiometricEnrolled, d.PushToken) = ("0.9.0", true, "tok"));
        _h.Manifests.Items.Add(new MobileOfflineCacheManifest { MobileDeviceSessionId = device.Id, EntityName = "products", RecordCount = 4, StorageBytes = 99, LastSyncedAt = MobileHarness.Now });
        _h.UseSession(null, "device-1");

        var payload = await Handler().Handle(new GetBootstrapQuery(), default);

        var summary = Section(payload, "device");
        Assert.Equal(device.Id, summary["id"]);
        Assert.True((bool)summary["biometric_enrolled"]!);
        Assert.True((bool)summary["push_registered"]!);
        var app = Section(payload, "app");
        Assert.Equal("1.0.0", app["min_version"]);
        Assert.True((bool)app["update_required"]!);
        var sync = Section(payload, "sync");
        Assert.Equal(MobileSyncEntities.Names, sync["entities"]);
        Assert.Equal(200, sync["page_size"]);
        var manifest = Assert.Single((IEnumerable<Dictionary<string, object?>>)sync["manifest"]!);
        Assert.Equal("products", manifest["entity_name"]);
        Assert.Equal(4, manifest["record_count"]);
    }

    [Fact]
    public async Task UpToDateApp_DoesNotNeedAnUpdate()
    {
        _ = _h.AddDevice(configure: d => d.AppVersion = "1.4.0");
        _h.UseSession(null, "device-1");
        var withoutVersion = _h.AddDevice(deviceId: "device-2");
        withoutVersion.AppVersion = null;

        var current = await Handler().Handle(new GetBootstrapQuery(), default);
        _h.UseSession(null, "device-2");
        var unknown = await Handler().Handle(new GetBootstrapQuery(), default);

        Assert.False((bool)Section(current, "app")["update_required"]!);
        Assert.False((bool)Section(unknown, "app")["update_required"]!);
        Assert.False((bool)Section(unknown, "device")["push_registered"]!);
    }

    [Fact]
    public async Task Badges_CountTheUnreadPublishedDocumentsOfTheUser()
    {
        _h.Documents.Items.Add(new PayslipDocument { UserId = _h.UserId, PublishedAt = MobileHarness.Now });
        _h.Documents.Items.Add(new PayslipDocument { UserId = _h.UserId, PublishedAt = MobileHarness.Now, ReadAt = MobileHarness.Now });
        _h.Documents.Items.Add(new PayslipDocument { UserId = _h.UserId });
        _h.Documents.Items.Add(new PayslipDocument { UserId = Guid.NewGuid(), PublishedAt = MobileHarness.Now });

        var payload = await Handler().Handle(new GetBootstrapQuery(), default);

        Assert.Equal(1, Section(payload, "badges")["unread_documents"]);
    }

    [Fact]
    public async Task Attendance_IsTakenFromTheAttendanceSource()
    {
        var open = new Dictionary<string, object?>(StringComparer.Ordinal) { ["id"] = 1 };
        IReadOnlyList<IReadOnlyDictionary<string, object?>> sites = [new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = "HQ" }];
        _h.Attendance.Setup(a => a.ReadAsync(_h.UserId, It.IsAny<CancellationToken>())).ReturnsAsync(new MobileAttendance(open, sites, []));

        var payload = await Handler().Handle(new GetBootstrapQuery(), default);

        var attendance = Section(payload, "attendance");
        Assert.Same(open, attendance["open_entry"]);
        Assert.Same(sites, attendance["work_sites"]);
        Assert.Empty((IReadOnlyList<IReadOnlyDictionary<string, object?>>)attendance["upcoming_shifts"]!);
    }

    [Fact]
    public async Task Bootstrap_RefusesAnAnonymousCallerAnUnknownUserAndAMissingCompany()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, default));

        _h.SignInAs(Guid.NewGuid());
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Handler().Handle(new GetBootstrapQuery(), default));

        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Handler().Handle(new GetBootstrapQuery(), default));

        _h.SignInAs(_h.UserId);
        _h.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => Handler().Handle(new GetBootstrapQuery(), default));

        _h.TenantProvider.SetupGet(t => t.TenantId).Returns(Guid.NewGuid());
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetBootstrapQuery(), default));
    }
}
