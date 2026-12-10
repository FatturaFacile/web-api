// <copyright file="MobileWorkforceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable SA1202, SA1204 // Tests read top-down after the shared helpers.

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Tenants;
using FatturaFacile.Application.Mobile.Workforce;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobileWorkforceTests
{
    private readonly MobileHarness _h = new();

    private static string[] Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private WorkSite AddSite(string name = "Depot", bool active = true)
    {
        var site = new WorkSite { Name = name, Latitude = 46.0m, Longitude = 8.9m, IsActive = active };
        site.AssignTenant(_h.TenantId);
        _h.Sites.Items.Add(site);
        return site;
    }

    private EmployeeShift AddShift(DateTime startsAt, TimeSpan? length = null, Guid? userId = null, Guid? siteId = null)
    {
        var shift = new EmployeeShift { UserId = userId ?? _h.UserId, WorkSiteId = siteId, StartsAt = startsAt, EndsAt = startsAt + (length ?? TimeSpan.FromHours(8)) };
        shift.AssignTenant(_h.TenantId);
        _h.Shifts.Items.Add(shift);
        return shift;
    }

    private void AllowAttendanceAdministration(bool allowed) =>
        _h.ModuleGate
            .Setup(g => g.AllowsAsync(It.IsAny<Guid?>(), It.IsAny<Guid?>(), MobileModule.AttendanceAdmin, It.IsAny<ModuleAccessLevel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(allowed);

    private ListShiftsQueryHandler ShiftLister() => new(_h.Shifts, _h.Sites, _h.ModuleGate.Object, _h.CurrentUser.Object, _h.TenantProvider.Object, _h.Clock.Object);

    private CreateShiftCommandHandler ShiftCreator() => new(_h.Shifts, _h.Sites, _h.Memberships, _h.TenantProvider.Object, _h.UnitOfWork.Object);

    [Fact]
    public void Domain_DefaultsToAnActiveSiteOf150MetresAndARegularShift()
    {
        var site = new WorkSite();
        var shift = new EmployeeShift();

        Assert.True(site.IsActive);
        Assert.Equal(150, site.RadiusMeters);
        Assert.Equal(ShiftTypes.Regular, shift.ShiftType);
        Assert.Equal(["regular", "night", "on_call", "holiday"], ShiftTypes.All);
        site.AssignTenant(_h.TenantId);
        shift.AssignTenant(_h.TenantId);
        Assert.Equal(_h.TenantId, site.TenantId);
        Assert.Equal(_h.TenantId, shift.TenantId);
    }

    [Fact]
    public async Task WorkSites_ListsTheActiveOnesByName()
    {
        var zurich = AddSite("Zurich");
        var basel = AddSite("basel");
        _ = AddSite("Closed", active: false);

        var sites = await new ListWorkSitesQueryHandler(_h.Sites).Handle(new ListWorkSitesQuery(), default);

        Assert.Equal([basel.Id, zurich.Id], [.. sites.Select(s => s.Id)]);
        Assert.Equal(46.0m, sites[0].Latitude);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new ListWorkSitesQueryHandler(_h.Sites).Handle(null!, default));
    }

    [Fact]
    public async Task WorkSites_CreateStoresTheSite_WithTheDefaultsOfLaravel()
    {
        var handler = new CreateWorkSiteCommandHandler(_h.Sites, _h.UnitOfWork.Object);

        var plain = await handler.Handle(new CreateWorkSiteCommand("Lugano", 46.01m, 8.96m, null, null), default);
        var custom = await handler.Handle(new CreateWorkSiteCommand("Bellinzona", -45m, -179.5m, 300, false), default);

        Assert.Equal(150, plain.RadiusMeters);
        Assert.True(plain.IsActive);
        Assert.Equal(300, custom.RadiusMeters);
        Assert.False(custom.IsActive);
        Assert.Equal(2, _h.Sites.Added.Count);
        Assert.Equal(2, _h.Saves);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task WorkSites_UpdateChangesOnlyTheSentFields()
    {
        var site = AddSite("Depot");
        var handler = new UpdateWorkSiteCommandHandler(_h.Sites, _h.UnitOfWork.Object);

        var renamed = await handler.Handle(new UpdateWorkSiteCommand(site.Id, new Optional<string?>("Main depot"), default, default, default, default), default);
        var moved = await handler.Handle(new UpdateWorkSiteCommand(site.Id, default, new Optional<decimal?>(47m), new Optional<decimal?>(9m), new Optional<int?>(500), new Optional<bool?>(false)), default);

        Assert.Equal("Main depot", renamed.Name);
        Assert.Equal(46.0m, renamed.Latitude);
        Assert.True(renamed.IsActive);
        Assert.Equal("Main depot", moved.Name);
        Assert.Equal((47m, 9m, 500, false), (moved.Latitude, moved.Longitude, moved.RadiusMeters, moved.IsActive));
        Assert.Equal(2, _h.Sites.Updated.Count);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new UpdateWorkSiteCommand(Guid.NewGuid(), default, default, default, default, default), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task WorkSites_DeleteRemovesTheSite()
    {
        var site = AddSite();
        var handler = new DeleteWorkSiteCommandHandler(_h.Sites, _h.UnitOfWork.Object);

        _ = await handler.Handle(new DeleteWorkSiteCommand(site.Id), default);

        Assert.Empty(_h.Sites.Items);
        Assert.Equal(1, _h.Saves);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteWorkSiteCommand(site.Id), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public void WorkSiteValidators_CheckTheRanges()
    {
        var create = new CreateWorkSiteCommandValidator();

        Assert.True(create.Validate(new CreateWorkSiteCommand("A", 90m, -180m, 10, true)).IsValid);
        Assert.True(create.Validate(new CreateWorkSiteCommand("A", -90m, 180m, 5000, null)).IsValid);
        Assert.Equal(["Latitude", "Longitude", "Name"], Fields(create.Validate(new CreateWorkSiteCommand(null, null, null, null, null))));
        Assert.Equal(["Latitude", "Longitude", "Name", "radius_meters"], Fields(create.Validate(new CreateWorkSiteCommand(new string('n', 151), 90.1m, -180.1m, 9, null))));
        Assert.Equal(["radius_meters"], Fields(create.Validate(new CreateWorkSiteCommand("A", 0m, 0m, 5001, null))));
    }

    [Fact]
    public void WorkSiteUpdateValidator_AcceptsAbsentFieldsAndRefusesEmptyOnesThatWereSent()
    {
        var validator = new UpdateWorkSiteCommandValidator();
        var id = Guid.NewGuid();
        var untouched = new UpdateWorkSiteCommand(id, default, default, default, default, default);
        var nulls = new UpdateWorkSiteCommand(id, new Optional<string?>(null), new Optional<decimal?>(null), new Optional<decimal?>(null), new Optional<int?>(null), new Optional<bool?>(null));
        var ranges = new UpdateWorkSiteCommand(id, new Optional<string?>(new string('n', 151)), new Optional<decimal?>(91m), new Optional<decimal?>(181m), new Optional<int?>(9), new Optional<bool?>(true));
        var good = new UpdateWorkSiteCommand(id, new Optional<string?>("Ok"), new Optional<decimal?>(1m), new Optional<decimal?>(2m), new Optional<int?>(10), new Optional<bool?>(false));

        Assert.True(validator.Validate(untouched).IsValid);
        Assert.True(validator.Validate(good).IsValid);
        Assert.Equal(["is_active", "latitude", "longitude", "name", "radius_meters"], Fields(validator.Validate(nulls)));
        Assert.Equal(["latitude", "longitude", "name", "radius_meters"], Fields(validator.Validate(ranges)));
    }

    [Fact]
    public async Task Shifts_DefaultToThisWeekAndTheNextThree()
    {
        var site = AddSite("Plant");
        var inside = AddShift(new DateTime(2026, 6, 16, 8, 0, 0, DateTimeKind.Utc), siteId: site.Id);
        var last = AddShift(new DateTime(2026, 7, 12, 8, 0, 0, DateTimeKind.Utc));
        _ = AddShift(new DateTime(2026, 7, 13, 8, 0, 0, DateTimeKind.Utc));
        _ = AddShift(new DateTime(2026, 6, 14, 8, 0, 0, DateTimeKind.Utc));
        _ = AddShift(new DateTime(2026, 6, 16, 8, 0, 0, DateTimeKind.Utc), userId: Guid.NewGuid());

        var shifts = await ShiftLister().Handle(new ListShiftsQuery(null, null, null), default);

        Assert.Equal([inside.Id, last.Id], [.. shifts.Select(s => s.Id)]);
        Assert.Equal("Plant", shifts[0].WorkSite!.Name);
        Assert.Equal(site.Id, shifts[0].WorkSiteId);
        Assert.Null(shifts[1].WorkSite);
    }

    [Fact]
    public async Task Shifts_HonourAnExplicitWindow_AndKeepShiftsThatOverlapIt()
    {
        var overlapping = AddShift(new DateTime(2026, 6, 20, 22, 0, 0, DateTimeKind.Utc), TimeSpan.FromHours(8));
        _ = AddShift(new DateTime(2026, 6, 22, 8, 0, 0, DateTimeKind.Utc));

        var shifts = await ShiftLister().Handle(
            new ListShiftsQuery(new DateTime(2026, 6, 21, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 21, 12, 0, 0, DateTimeKind.Utc), null),
            default);

        Assert.Equal([overlapping.Id], [.. shifts.Select(s => s.Id)]);
    }

    [Fact]
    public async Task Shifts_OfAnotherEmployeeNeedTheAttendanceAdministration()
    {
        var other = Guid.NewGuid();
        var theirs = AddShift(new DateTime(2026, 6, 16, 8, 0, 0, DateTimeKind.Utc), userId: other);
        _ = AddShift(new DateTime(2026, 6, 17, 8, 0, 0, DateTimeKind.Utc));

        AllowAttendanceAdministration(allowed: false);
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => ShiftLister().Handle(new ListShiftsQuery(null, null, other), default));
        AllowAttendanceAdministration(allowed: true);
        var visible = await ShiftLister().Handle(new ListShiftsQuery(null, null, other), default);
        AllowAttendanceAdministration(allowed: false);
        var own = await ShiftLister().Handle(new ListShiftsQuery(null, null, _h.UserId), default);

        Assert.Equal([theirs.Id], [.. visible.Select(s => s.Id)]);
        Assert.Single(own);
        Assert.NotEqual(theirs.Id, own[0].Id);
    }

    [Fact]
    public async Task Shifts_RequireASignedInUserAndARequest()
    {
        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => ShiftLister().Handle(new ListShiftsQuery(null, null, null), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => ShiftLister().Handle(null!, default));
    }

    [Fact]
    public void ShiftListValidator_RefusesAWindowThatEndsBeforeItStarts()
    {
        var validator = new ListShiftsQueryValidator();
        var start = MobileHarness.Now;

        Assert.True(validator.Validate(new ListShiftsQuery(start, start, null)).IsValid);
        Assert.True(validator.Validate(new ListShiftsQuery(start, null, null)).IsValid);
        Assert.True(validator.Validate(new ListShiftsQuery(null, start, null)).IsValid);
        Assert.Equal(["to"], Fields(validator.Validate(new ListShiftsQuery(start, start.AddTicks(-1), null))));
    }

    [Fact]
    public async Task Shifts_CreateStoresTheShiftOfAMember()
    {
        var employee = _h.AddUser("Eva Employee");
        var site = AddSite("Plant");

        var regular = await ShiftCreator().Handle(new CreateShiftCommand(employee.Id, site.Id, MobileHarness.Now, MobileHarness.Now.AddHours(8), null, "early"), default);
        var night = await ShiftCreator().Handle(new CreateShiftCommand(employee.Id, null, MobileHarness.Now, MobileHarness.Now.AddHours(8), ShiftTypes.Night, null), default);

        Assert.Equal(ShiftTypes.Regular, regular.ShiftType);
        Assert.Equal("Plant", regular.WorkSite!.Name);
        Assert.Equal("early", regular.Notes);
        Assert.Equal(ShiftTypes.Night, night.ShiftType);
        Assert.Null(night.WorkSite);
        Assert.Null(night.WorkSiteId);
        Assert.Equal(2, _h.Shifts.Added.Count);
        Assert.Equal(2, _h.Saves);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => ShiftCreator().Handle(null!, default));
    }

    [Fact]
    public async Task Shifts_CreateRefusesAnEmployeeOfAnotherCompanyAndAnUnknownSite()
    {
        var stranger = Guid.NewGuid();
        _h.Memberships.Items.Add(new TenantMembership(Guid.NewGuid(), stranger));
        var employee = _h.AddUser("Eva Employee");
        var foreign = Guid.NewGuid();

        var user = await Assert.ThrowsAsync<FieldRuleViolationException>(() => ShiftCreator().Handle(new CreateShiftCommand(stranger, null, MobileHarness.Now, MobileHarness.Now.AddHours(1), null, null), default));
        var site = await Assert.ThrowsAsync<FieldRuleViolationException>(() => ShiftCreator().Handle(new CreateShiftCommand(employee.Id, foreign, MobileHarness.Now, MobileHarness.Now.AddHours(1), null, null), default));

        Assert.Equal((CreateShiftCommandHandler.UnknownUserCode, "user_id"), (user.Code, user.Field));
        Assert.Equal((CreateShiftCommandHandler.UnknownWorkSiteCode, "work_site_id"), (site.Code, site.Field));
        Assert.Empty(_h.Shifts.Added);
    }

    [Fact]
    public void ShiftCreateValidator_ChecksTheRequiredFieldsTheOrderAndTheChoices()
    {
        var validator = new CreateShiftCommandValidator();
        var start = MobileHarness.Now;
        var user = Guid.NewGuid();

        Assert.True(validator.Validate(new CreateShiftCommand(user, null, start, start.AddHours(1), "on_call", "n")).IsValid);
        Assert.Equal(["ends_at", "starts_at", "user_id"], Fields(validator.Validate(new CreateShiftCommand(null, null, null, null, null, null))));
        Assert.Equal(["ends_at"], Fields(validator.Validate(new CreateShiftCommand(user, null, start, start, null, null))));
        Assert.Equal(["Notes", "shift_type"], Fields(validator.Validate(new CreateShiftCommand(user, null, start, start.AddHours(1), "weekend", new string('n', 501)))));
    }

    [Fact]
    public async Task Shifts_DeleteRemovesTheShift()
    {
        var shift = AddShift(MobileHarness.Now);
        var handler = new DeleteShiftCommandHandler(_h.Shifts, _h.UnitOfWork.Object);

        _ = await handler.Handle(new DeleteShiftCommand(shift.Id), default);

        Assert.Empty(_h.Shifts.Items);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteShiftCommand(shift.Id), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Attendance_ReportsTheActiveSitesAndTheShiftsOfTheNextSevenDays()
    {
        var site = AddSite("Plant");
        _ = AddSite("Closed", active: false);
        var next = AddShift(MobileHarness.Now.AddDays(1), siteId: site.Id);
        var running = AddShift(MobileHarness.Now.AddHours(-2));
        _ = AddShift(MobileHarness.Now.AddDays(8));
        _ = AddShift(MobileHarness.Now.AddDays(-3));
        _ = AddShift(MobileHarness.Now.AddDays(2), userId: Guid.NewGuid());
        var source = new RepositoryMobileAttendanceSource(_h.Sites, _h.Shifts, _h.Clock.Object);

        var attendance = await source.ReadAsync(_h.UserId, default);

        Assert.Null(attendance.OpenEntry);
        var listed = Assert.Single(attendance.WorkSites);
        Assert.Equal(site.Id, listed["id"]);
        Assert.Equal("Plant", listed["name"]);
        Assert.Equal(150, listed["radius_meters"]);
        Assert.Equal([running.Id, next.Id], [.. attendance.UpcomingShifts.Select(s => (Guid)s["id"]!)]);
        Assert.Equal(site.Id, attendance.UpcomingShifts[1]["work_site_id"]);
        Assert.Equal("regular", attendance.UpcomingShifts[1]["shift_type"]);
    }

    [Fact]
    public async Task Attendance_ListsAtMostFourteenShifts()
    {
        for (var day = 0; day < 20; day++)
        {
            _ = AddShift(MobileHarness.Now.AddHours(1 + day));
        }

        var attendance = await new RepositoryMobileAttendanceSource(_h.Sites, _h.Shifts, _h.Clock.Object).ReadAsync(_h.UserId, default);

        Assert.Equal(14, attendance.UpcomingShifts.Count);
        Assert.Empty(attendance.WorkSites);
    }

    [Fact]
    public async Task Tenants_ListTheCompaniesOfTheUserByName()
    {
        var beta = new Tenant("Beta", "Beta SA", "IT", "EUR");
        _h.Tenants.Items.Add(beta);
        _h.Memberships.Items.Add(new TenantMembership(beta.Id, _h.UserId, TenantRoles.Member));
        _h.Memberships.Items.Add(new TenantMembership(Guid.NewGuid(), Guid.NewGuid(), TenantRoles.Owner));
        var reader = new UserTenantAccessReader(_h.Memberships, _h.Tenants, new InMemoryRepository<ModulePermission>());
        var handler = new ListMobileTenantsQueryHandler(reader, _h.CurrentUser.Object);

        var tenants = await handler.Handle(new ListMobileTenantsQuery(), default);

        Assert.Equal(["Acme", "Beta"], [.. tenants.Select(t => t.TenantName)]);
        Assert.Equal([TenantRoles.Owner, TenantRoles.Member], [.. tenants.Select(t => t.Role)]);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new ListMobileTenantsQuery(), default));
    }

    [Fact]
    public void AddMobile_RegistersTheSyncPayslipAndAttendanceServices()
    {
        var services = new ServiceCollection();

        _ = services.AddMobile();

        Assert.Contains(services, d => d.ServiceType == typeof(FatturaFacile.Application.Mobile.Sync.MobileSyncAccess));
        Assert.Contains(services, d => d.ServiceType == typeof(FatturaFacile.Application.Mobile.Payslips.PayslipReadReceipts));
        Assert.Contains(services, d => d.ServiceType == typeof(IMobileAttendanceSource) && d.ImplementationType == typeof(RepositoryMobileAttendanceSource));
    }
}
