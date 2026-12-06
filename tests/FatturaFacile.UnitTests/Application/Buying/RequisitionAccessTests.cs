// <copyright file="RequisitionAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionAccessTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void RequireUserId_ReturnsTheCaller() =>
        Assert.Equal(_harness.ActingUser, Access().RequireUserId());

    [Fact]
    public void RequireUserId_WithoutASession_IsForbidden()
    {
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        Assert.Throws<ForbiddenAccessException>(() => Access().RequireUserId());
    }

    [Fact]
    public async Task Role_IsTheRoleOfTheCallerInTheTenant()
    {
        _ = _harness.ActAs(TenantRoles.Admin);

        Assert.Equal(TenantRoles.Admin, await Access().RoleAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Role_WithoutAMembershipOrASession_IsNull()
    {
        var withoutMembership = await Access().RoleAsync(CancellationToken.None);
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);
        var withoutSession = await Access().RoleAsync(CancellationToken.None);

        Assert.Null(withoutMembership);
        Assert.Null(withoutSession);
    }

    [Theory]
    [InlineData(TenantRoles.Owner)]
    [InlineData(TenantRoles.Admin)]
    [InlineData("purchasing")]
    [InlineData("procurement_manager")]
    public async Task EnsureCanChange_AManagerMayChangeAnotherUsersRequisition(string role)
    {
        _ = _harness.ActAs(role);
        var requisition = _harness.AddRequisition();

        var error = await Record.ExceptionAsync(() => Access().EnsureCanChangeAsync(requisition, legacy: false, CancellationToken.None));

        Assert.Null(error);
    }

    [Fact]
    public async Task EnsureCanChange_TheRequesterAndTheCreatorMayChangeTheirOwnRequisition()
    {
        var byRequester = _harness.AddRequisition(requester: _harness.ActingUser);
        var byCreator = _harness.AddRequisition();
        byCreator.StampCreated(_harness.Now, _harness.ActingUser);

        Assert.Null(await Record.ExceptionAsync(() => Access().EnsureCanChangeAsync(byRequester, legacy: false, CancellationToken.None)));
        Assert.Null(await Record.ExceptionAsync(() => Access().EnsureCanChangeAsync(byCreator, legacy: false, CancellationToken.None)));
    }

    [Theory]
    [InlineData(TenantRoles.Member)]
    [InlineData(TenantRoles.Accountant)]
    public async Task EnsureCanChange_AnyoneElseIsForbidden(string role)
    {
        _ = _harness.ActAs(role);
        var requisition = _harness.AddRequisition();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().EnsureCanChangeAsync(requisition, legacy: false, CancellationToken.None));
    }

    [Fact]
    public async Task EnsureCanChange_ACallerWithoutAMembershipIsForbidden()
    {
        var requisition = _harness.AddRequisition();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().EnsureCanChangeAsync(requisition, legacy: false, CancellationToken.None));
    }

    [Fact]
    public async Task EnsureCanChange_TheLegacyRulesLetAnyoneChange()
    {
        var requisition = _harness.AddRequisition();

        Assert.Null(await Record.ExceptionAsync(() => Access().EnsureCanChangeAsync(requisition, legacy: true, CancellationToken.None)));
    }

    [Fact]
    public async Task EnsureCanChange_NullRequisition_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Access().EnsureCanChangeAsync(null!, legacy: false, CancellationToken.None));

    [Theory]
    [InlineData(TenantRoles.Owner)]
    [InlineData(TenantRoles.Admin)]
    [InlineData("purchasing")]
    [InlineData("procurement_manager")]
    [InlineData(TenantRoles.Accountant)]
    public async Task EnsureCanConvert_AProcurementRoleMayConvert(string role)
    {
        _ = _harness.ActAs(role);

        Assert.Null(await Record.ExceptionAsync(() => Access().EnsureCanConvertAsync(CancellationToken.None)));
    }

    [Fact]
    public async Task EnsureCanConvert_AMemberMayNot()
    {
        _ = _harness.ActAs(TenantRoles.Member);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().EnsureCanConvertAsync(CancellationToken.None));
    }

    [Fact]
    public void IsOwnerOf_IsTheRequesterOrTheCreator()
    {
        var mine = _harness.AddRequisition(requester: _harness.ActingUser);
        var created = _harness.AddRequisition();
        created.StampCreated(_harness.Now, _harness.ActingUser);
        var other = _harness.AddRequisition();

        Assert.True(Access().IsOwnerOf(mine));
        Assert.True(Access().IsOwnerOf(created));
        Assert.False(Access().IsOwnerOf(other));
    }

    [Fact]
    public void IsOwnerOf_WithoutASessionOrARequisition()
    {
        var requisition = _harness.AddRequisition();
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        Assert.False(Access().IsOwnerOf(requisition));
        Assert.Throws<ArgumentNullException>(() => Access().IsOwnerOf(null!));
    }

    private RequisitionAccess Access() => _harness.Service<RequisitionAccess>();
}
