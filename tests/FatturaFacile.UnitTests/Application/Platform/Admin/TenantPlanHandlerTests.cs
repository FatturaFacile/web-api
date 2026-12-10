// <copyright file="TenantPlanHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Admin;

public sealed class TenantPlanHandlerTests
{
    private readonly AdminHarness _harness = new();

    [Fact]
    public async Task Describe_UsesThePlanLimitsAndCountsActivePeopleAndInvitations()
    {
        var tenant = _harness.AddTenant();
        tenant.ChangePlan("standard");
        _ = _harness.AddMembership(tenant.Id, Guid.NewGuid());
        _ = _harness.AddMembership(tenant.Id, Guid.NewGuid(), suspended: true);
        _ = _harness.AddMembership(Guid.NewGuid(), Guid.NewGuid());
        _harness.PendingInvitations = 2;

        var plan = await _harness.Describer().DescribeAsync(tenant, CancellationToken.None);

        Assert.Equal("standard", plan.PlanCode);
        Assert.Equal(10, plan.MaxUsers);
        Assert.Equal(3, plan.MaxCustomRoles);
        Assert.Equal(1, plan.ActiveUsers);
        Assert.Equal(2, plan.PendingInvitations);
        Assert.Equal(0, plan.CustomRoles);
        Assert.Equal(AdminAccessCatalog.Plans, plan.Plans);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Describer().DescribeAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Describe_LetsTheTenantOverridesWinAndToleratesAnUnknownPlan()
    {
        var tenant = _harness.AddTenant();
        tenant.ChangePlan("legacy");
        tenant.ChangeLimits(7, 2);

        var plan = await _harness.Describer().DescribeAsync(tenant, CancellationToken.None);

        Assert.Equal(7, plan.MaxUsers);
        Assert.Equal(2, plan.MaxCustomRoles);
        tenant.ChangeLimits(null, null);
        var unlimited = await _harness.Describer().DescribeAsync(tenant, CancellationToken.None);
        Assert.Null(unlimited.MaxUsers);
        Assert.Null(unlimited.MaxCustomRoles);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsSentAndAuditsTheChange()
    {
        var tenant = _harness.AddTenant();
        tenant.ChangeLimits(5, 1);
        SecurityAuditRecord? recorded = null;
        _ = _harness.Audit.Setup(a => a.RecordAsync(It.IsAny<SecurityAuditRecord>(), It.IsAny<CancellationToken>()))
            .Callback<SecurityAuditRecord, CancellationToken>((record, _) => recorded = record)
            .Returns(Task.CompletedTask);

        var plan = await Handler().Handle(new UpdateTenantPlanCommand(tenant.Id) { PlanCode = new Optional<string?>("starter") }, CancellationToken.None);

        Assert.Equal("starter", tenant.PlanCode);
        Assert.Equal(5, tenant.MaxUsers);
        Assert.Equal(1, tenant.MaxCustomRoles);
        Assert.Equal("starter", plan.PlanCode);
        Assert.Equal(SecurityAuditEvents.AccessPlanChanged, recorded!.EventType);
        Assert.Equal(tenant.Id, recorded.TenantId);
        Assert.Contains("\"before\"", recorded.Reason, StringComparison.Ordinal);
        Assert.Contains("enterprise", recorded.Reason, StringComparison.Ordinal);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_CanSetAndClearTheOverrides()
    {
        var tenant = _harness.AddTenant();

        _ = await Handler().Handle(new UpdateTenantPlanCommand(tenant.Id) { MaxUsers = new Optional<int?>(20), MaxCustomRoles = new Optional<int?>(4) }, CancellationToken.None);
        Assert.Equal(20, tenant.MaxUsers);
        Assert.Equal(4, tenant.MaxCustomRoles);
        _ = await Handler().Handle(new UpdateTenantPlanCommand(tenant.Id) { MaxUsers = new Optional<int?>(value: null) }, CancellationToken.None);

        Assert.Null(tenant.MaxUsers);
        Assert.Equal(4, tenant.MaxCustomRoles);
    }

    [Fact]
    public async Task Update_OfAnUnknownTenant_IsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new UpdateTenantPlanCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(AdminErrors.TenantNotFound, error.Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Validator_ChecksThePlanAndTheLimits()
    {
        var validator = new UpdateTenantPlanCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new UpdateTenantPlanCommand(id)).IsValid);
        Assert.True(validator.Validate(new UpdateTenantPlanCommand(id)
        {
            PlanCode = new Optional<string?>("professional"),
            MaxUsers = new Optional<int?>(1_000_000),
            MaxCustomRoles = new Optional<int?>(0),
        }).IsValid);
        Assert.True(validator.Validate(new UpdateTenantPlanCommand(id) { MaxUsers = new Optional<int?>(value: null), MaxCustomRoles = new Optional<int?>(value: null) }).IsValid);
        Assert.False(validator.Validate(new UpdateTenantPlanCommand(id) { PlanCode = new Optional<string?>("gold") }).IsValid);
        Assert.False(validator.Validate(new UpdateTenantPlanCommand(id) { PlanCode = new Optional<string?>(value: null) }).IsValid);
        Assert.False(validator.Validate(new UpdateTenantPlanCommand(id) { MaxUsers = new Optional<int?>(0) }).IsValid);
        Assert.False(validator.Validate(new UpdateTenantPlanCommand(id) { MaxUsers = new Optional<int?>(1_000_001) }).IsValid);
        Assert.False(validator.Validate(new UpdateTenantPlanCommand(id) { MaxCustomRoles = new Optional<int?>(-1) }).IsValid);
        Assert.False(validator.Validate(new UpdateTenantPlanCommand(id) { MaxCustomRoles = new Optional<int?>(100_001) }).IsValid);
    }

    private UpdateTenantPlanCommandHandler Handler() =>
        new(_harness.Tenants, _harness.Describer(), _harness.Audit.Object, _harness.UnitOfWork.Object);
}
