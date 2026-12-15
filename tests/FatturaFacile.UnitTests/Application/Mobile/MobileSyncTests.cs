// <copyright file="MobileSyncTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable SA1202, SA1204 // Tests read top-down after the shared helpers.

using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Sync;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobileSyncTests
{
    private readonly MobileHarness _h = new();

    private MobileSyncAccess Access() => new(_h.ModuleGate.Object, _h.CurrentUser.Object, _h.TenantProvider.Object);

    private GetSyncDeltaCommandHandler Handler() =>
        new(_h.SyncReader.Object, Access(), _h.Resolver, _h.Manifests, _h.CurrentUser.Object, _h.Clock.Object, _h.Options, _h.UnitOfWork.Object);

    private void AllowModules(bool allowed) =>
        _h.ModuleGate
            .Setup(g => g.AllowsAsync(It.IsAny<Guid?>(), It.IsAny<Guid?>(), It.IsAny<string>(), It.IsAny<ModuleAccessLevel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(allowed);

    private void Serve(MobileSyncBatch batch) =>
        _h.SyncReader
            .Setup(r => r.ReadAsync(It.IsAny<MobileSyncQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(batch);

    private static MobileSyncRow Row(DateTime at, bool deleted = false, string name = "row") =>
        new(Guid.CreateVersion7(), at, deleted, new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = name });

    [Fact]
    public void Cursor_RoundTripsTheInstantAndTheIdentifier()
    {
        var cursor = new MobileSyncCursor(new DateTime(2026, 6, 15, 9, 0, 0, 123, DateTimeKind.Utc), Guid.CreateVersion7());

        Assert.True(MobileSyncCursor.TryDecode(cursor.Encode(), out var decoded));

        Assert.Equal(cursor, decoded);
        Assert.Equal(DateTimeKind.Utc, decoded!.UpdatedAt.Kind);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not base64 !!")]
    [InlineData("AAAA")]
    public void Cursor_RefusesTextThatIsNotACursor(string? text)
    {
        Assert.False(MobileSyncCursor.TryDecode(text, out var cursor));
        Assert.Null(cursor);
    }

    [Theory]
    [InlineData("abc|00000000-0000-0000-0000-000000000001")]
    [InlineData("3155378976000000000|00000000-0000-0000-0000-000000000001")]
    [InlineData("100|not-a-guid")]
    [InlineData("100")]
    [InlineData("100|00000000-0000-0000-0000-000000000001|extra")]
    public void Cursor_RefusesMalformedContent(string content) =>
        Assert.False(MobileSyncCursor.TryDecode(Convert.ToBase64String(Encoding.UTF8.GetBytes(content)), out _));

    [Fact]
    public void Catalog_FindsEntitiesByNameAndAnnouncesThemInOrder()
    {
        Assert.Equal("crm", MobileSyncCatalog.Find("contacts")!.Module);
        Assert.Null(MobileSyncCatalog.Find("work_sites")!.Module);
        Assert.Null(MobileSyncCatalog.Find("unknown"));
        Assert.Null(MobileSyncCatalog.Find(null));
        Assert.Equal(MobileSyncCatalog.All.Select(e => e.Name), MobileSyncEntities.Names);
        Assert.Equal(10, MobileSyncCatalog.All.Count);
    }

    [Fact]
    public async Task Access_OnlyAsksTheGateForTheEntitiesOfAModule()
    {
        AllowModules(allowed: false);

        Assert.True(await Access().AllowsAsync(MobileSyncCatalog.Find("work_sites")!, default));
        Assert.False(await Access().AllowsAsync(MobileSyncCatalog.Find("contacts")!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Access().AllowsAsync(null!, default));
    }

    [Fact]
    public async Task ListEntities_OffersTheOpenEntitiesAndTheOnesOfTheModulesTheUserMayRead()
    {
        var handler = new ListSyncEntitiesQueryHandler(Access(), _h.Options);

        AllowModules(allowed: false);
        var restricted = await handler.Handle(new ListSyncEntitiesQuery(), default);
        AllowModules(allowed: true);
        var all = await handler.Handle(new ListSyncEntitiesQuery(), default);

        Assert.Equal(["products", "warehouses", "time_entries", "work_sites", "employee_shifts", "payslip_documents"], restricted.Entities);
        Assert.Equal(MobileSyncEntities.Names, all.Entities);
        Assert.Equal(200, all.PageSize);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Delta_RefusesAnEntityTheSyncDoesNotOffer()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetSyncDeltaCommand("nope", null, null, null), default));

        Assert.Equal(GetSyncDeltaCommandHandler.UnknownEntityCode, error.Code);
        Assert.Equal("nope", error.Parameters["entity"]);
        _h.SyncReader.Verify(r => r.ReadAsync(It.IsAny<MobileSyncQuery>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Delta_RefusesAnEntityOfAModuleTheUserMayNotRead()
    {
        AllowModules(allowed: false);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new GetSyncDeltaCommand("contacts", null, null, null), default));

        Assert.Equal(GetSyncDeltaCommandHandler.SyncForbiddenCode, error.Code);
        Assert.Equal("contacts", error.Parameters["entity"]);
    }

    [Fact]
    public async Task Delta_RequiresASignedInUserAndARequest()
    {
        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Handler().Handle(new GetSyncDeltaCommand("work_sites", null, null, null), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, default));
    }

    [Fact]
    public async Task Delta_SplitsDeletedRecordsFromChangedOnes_AndHandsOutNoCursorOnTheLastPage()
    {
        var changed = Row(MobileHarness.Now.AddMinutes(-3), name: "kept");
        var removed = Row(MobileHarness.Now.AddMinutes(-2), deleted: true);
        Serve(new MobileSyncBatch([changed, removed], HasMore: false));

        var delta = await Handler().Handle(new GetSyncDeltaCommand("work_sites", null, null, null), default);

        Assert.Equal("kept", Assert.Single(delta.Data)["name"]);
        Assert.Equal([removed.Id], delta.Deleted);
        Assert.Null(delta.NextCursor);
        Assert.False(delta.HasMore);
        Assert.Equal(MobileHarness.Now.ToString("O", System.Globalization.CultureInfo.InvariantCulture), delta.ServerTime);
    }

    [Fact]
    public async Task Delta_ContinuesAfterTheLastRecordOfAFullPage_AndDoesNotTouchTheManifest()
    {
        _ = _h.AddDevice(deviceId: "dev");
        _h.UseSession(null, "dev");
        var first = Row(MobileHarness.Now.AddMinutes(-5));
        var last = Row(MobileHarness.Now.AddMinutes(-4));
        Serve(new MobileSyncBatch([first, last], HasMore: true));

        var delta = await Handler().Handle(new GetSyncDeltaCommand("work_sites", null, null, 2), default);

        Assert.True(delta.HasMore);
        Assert.True(MobileSyncCursor.TryDecode(delta.NextCursor, out var next));
        Assert.Equal(new MobileSyncCursor(last.UpdatedAt, last.Id), next);
        Assert.Empty(_h.Manifests.Items);
        Assert.Equal(0, _h.Saves);
    }

    [Fact]
    public async Task Delta_PassesTheQueryToTheReader_AndClampsTheLimit()
    {
        var after = new MobileSyncCursor(MobileHarness.Now.AddHours(-1), Guid.CreateVersion7());
        MobileSyncQuery? seen = null;
        _h.SyncReader
            .Setup(r => r.ReadAsync(It.IsAny<MobileSyncQuery>(), It.IsAny<CancellationToken>()))
            .Callback((MobileSyncQuery query, CancellationToken _) => seen = query)
            .ReturnsAsync(MobileSyncBatch.Empty);
        var since = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Unspecified);

        _ = await Handler().Handle(new GetSyncDeltaCommand("employee_shifts", since, after.Encode(), 9999), default);

        Assert.Equal("employee_shifts", seen!.Entity);
        Assert.Equal(_h.UserId, seen.UserId);
        Assert.Equal(500, seen.Limit);
        Assert.Equal(after, seen.After);
        Assert.Equal(DateTimeKind.Utc, seen.Since!.Value.Kind);
        Assert.Equal(since.Ticks, seen.Since.Value.Ticks);

        _ = await Handler().Handle(new GetSyncDeltaCommand("employee_shifts", null, null, null), default);
        Assert.Equal(200, seen.Limit);
        Assert.Null(seen.Since);
        Assert.Null(seen.After);
    }

    [Fact]
    public async Task Delta_RecordsACompletedPassInTheManifestOfTheDevice()
    {
        var device = _h.AddDevice(deviceId: "dev");
        _h.UseSession(null, "dev");
        Serve(MobileSyncBatch.Empty);

        _ = await Handler().Handle(new GetSyncDeltaCommand("work_sites", null, null, null), default);
        var created = Assert.Single(_h.Manifests.Added);
        _h.Clock.SetupGet(c => c.UtcNow).Returns(MobileHarness.Now.AddHours(1));
        _ = await Handler().Handle(new GetSyncDeltaCommand("work_sites", null, null, null), default);

        Assert.Equal(device.Id, created.MobileDeviceSessionId);
        Assert.Equal("work_sites", created.EntityName);
        Assert.Equal(device.TenantId, created.TenantId);
        Assert.Equal(MobileHarness.Now.AddHours(1), created.LastSyncedAt);
        Assert.Same(created, Assert.Single(_h.Manifests.Updated));
        Assert.Equal(2, _h.Saves);
    }

    [Fact]
    public async Task Delta_LeavesTheManifestAloneWhenTheRequestDoesNotComeFromARegisteredDevice()
    {
        Serve(MobileSyncBatch.Empty);

        _ = await Handler().Handle(new GetSyncDeltaCommand("work_sites", null, null, null), default);

        Assert.Empty(_h.Manifests.Added);
        Assert.Equal(0, _h.Saves);
    }

    [Fact]
    public void Validator_ChecksTheLimitAndTheCursor()
    {
        var validator = new GetSyncDeltaCommandValidator();
        var cursor = new MobileSyncCursor(MobileHarness.Now, Guid.CreateVersion7()).Encode();

        Assert.True(validator.Validate(new GetSyncDeltaCommand("work_sites", null, cursor, 500)).IsValid);
        Assert.True(validator.Validate(new GetSyncDeltaCommand("work_sites", null, null, null)).IsValid);
        Assert.Equal(["Limit"], [.. validator.Validate(new GetSyncDeltaCommand("work_sites", null, null, 0)).Errors.Select(e => e.PropertyName)]);
        Assert.Equal(["Limit"], [.. validator.Validate(new GetSyncDeltaCommand("work_sites", null, null, 501)).Errors.Select(e => e.PropertyName)]);
        Assert.Equal(["Cursor"], [.. validator.Validate(new GetSyncDeltaCommand("work_sites", null, "garbage!", null)).Errors.Select(e => e.PropertyName)]);
    }

    [Fact]
    public void Batch_HasAnEmptyInstance()
    {
        Assert.Empty(MobileSyncBatch.Empty.Rows);
        Assert.False(MobileSyncBatch.Empty.HasMore);
    }
}
