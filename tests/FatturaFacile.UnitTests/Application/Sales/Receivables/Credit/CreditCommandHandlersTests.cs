// <copyright file="CreditCommandHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Credit;

public sealed class CreditCommandHandlersTests
{
    private readonly CreditManagementHarness _harness = new();

    [Fact]
    public Task UpdateCustomerLimit_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => UpdateLimitHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task UpdateCustomerLimit_SetsTheLimitAndEvaluatesTheProfile()
    {
        _harness.GiveRole(TenantRoles.Accountant);
        var customer = _harness.AddCustomer();
        var order = _harness.Sales.AddOrder(status: SalesOrderStatus.Confirmed, contact: customer.Id);
        _ = _harness.Sales.AddItem(order, quantity: 3m, unitPrice: 100m, taxRate: 0m);
        var command = new UpdateCustomerCreditLimitCommand { CustomerId = Set<Guid?>(customer.Id), CreditLimit = Set<decimal?>(200m) };

        var dto = await UpdateLimitHandler().Handle(command, CancellationToken.None);

        Assert.Equal((customer.Id, 200m, 300m, CreditStatuses.Hold), (dto.CustomerId, dto.CreditLimit, dto.PendingOrdersAmount, dto.CreditStatus));
        Assert.Equal(_harness.Receivables.UserId, Assert.Single(_harness.Receivables.ProfileRepository.Items).EvaluatedBy);
    }

    [Fact]
    public async Task UpdateCustomerLimit_ByAUserThatIsNotACreditManager_IsForbidden()
    {
        _harness.GiveRole("sales");
        var customer = _harness.AddCustomer();
        var command = new UpdateCustomerCreditLimitCommand { CustomerId = Set<Guid?>(customer.Id), CreditLimit = Set<decimal?>(200m) };

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => UpdateLimitHandler().Handle(command, CancellationToken.None));

        Assert.Empty(_harness.Receivables.ProfileRepository.Items);
    }

    [Fact]
    public Task ReleaseHold_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => ReleaseHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task ReleaseHold_ReleasesTheHoldAndConfirmsTheOrder()
    {
        _harness.GiveRole(CreditManagerGuard.SalesManagerRole);
        var order = _harness.Sales.AddOrder();
        var hold = await _harness.Receivables.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Over the limit", _harness.Receivables.UserId, CancellationToken.None);

        var dto = await ReleaseHandler().Handle(new ReleaseCustomerHoldCommand(hold.Id) { Notes = Set<string?>("Checked with the customer") }, CancellationToken.None);

        Assert.Equal((hold.Id.ToString(), CreditStatuses.HoldReleased), (dto.HoldId, dto.Status));
        Assert.Equal(("Checked with the customer", _harness.Receivables.UserId), (hold.ReleaseNotes, hold.ReleasedBy));
        Assert.Equal(SalesOrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public async Task ReleaseHold_OfAnAlreadyReleasedHold_IsAValidationError()
    {
        _harness.GiveRole(TenantRoles.Owner);
        var order = _harness.Sales.AddOrder();
        var hold = await _harness.Receivables.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Over the limit", userId: null, CancellationToken.None);
        _ = await ReleaseHandler().Handle(new ReleaseCustomerHoldCommand(hold.Id), CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ReleaseHandler().Handle(new ReleaseCustomerHoldCommand(hold.Id), CancellationToken.None));

        Assert.Equal(["status"], error.Errors.Keys);
    }

    [Fact]
    public async Task ReleaseHold_OfAnUnknownHold_IsNotFound()
    {
        _harness.GiveRole(TenantRoles.Admin);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => ReleaseHandler().Handle(new ReleaseCustomerHoldCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task ReleaseHold_ByAUserThatIsNotACreditManager_IsForbiddenAndKeepsTheHold()
    {
        var order = _harness.Sales.AddOrder();
        var hold = await _harness.Receivables.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Over the limit", userId: null, CancellationToken.None);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => ReleaseHandler().Handle(new ReleaseCustomerHoldCommand(hold.Id), CancellationToken.None));

        Assert.True(hold.IsActive);
    }

    [Fact]
    public Task SaveLimit_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => SaveHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task SaveLimit_Creates_WithTheDefaultsOfTheOmittedFields()
    {
        _harness.GiveRole(TenantRoles.Accountant);
        var customer = _harness.AddCustomer();
        var command = new SaveCreditLimitCommand
        {
            CustomerId = Set<Guid?>(customer.Id),
            Currency = Set<string?>("eur"),
            GrantedLimit = Set<decimal?>(1200m),
            ReactionPolicy = Set<string?>("credit_hold"),
            ValidFrom = Set<DateOnly?>(_harness.Today),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal((customer.Id, "EUR", 1200m, 0m, 0m, 0m), (dto.CustomerId, dto.Currency, dto.GrantedLimit, dto.InsuredLimit, dto.CoveragePercentage, dto.OverdueToleranceAmount));
        Assert.Equal(("credit_hold", _harness.Today, null, true, null, null), (dto.ReactionPolicy, dto.ValidFrom, dto.ValidTo, dto.IsActive, dto.MaxOverdueDays, dto.Notes));
        Assert.Equal(1200m, Assert.Single(_harness.Receivables.ProfileRepository.Items).CreditLimit);
    }

    [Fact]
    public async Task SaveLimit_Creates_WithEveryField()
    {
        _harness.GiveRole(TenantRoles.Owner);
        var customer = _harness.AddCustomer();
        var command = new SaveCreditLimitCommand
        {
            CustomerId = Set<Guid?>(customer.Id),
            Currency = Set<string?>("CHF"),
            GrantedLimit = Set<decimal?>(1500m),
            InsuredLimit = Set<decimal?>(800m),
            InsurerName = Set<string?>("Euler"),
            PolicyNumber = Set<string?>("POL-9"),
            CoveragePercentage = Set<decimal?>(85m),
            MaxOverdueDays = Set<int?>(30),
            OverdueToleranceAmount = Set<decimal?>(50m),
            ReactionPolicy = Set<string?>("block_delivery_note"),
            ValidFrom = Set<DateOnly?>(_harness.Today),
            ValidTo = Set<DateOnly?>(_harness.Today.AddDays(365)),
            IsActive = Set<bool?>(true),
            Notes = Set<string?>("Reviewed"),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("CHF", 1500m, 800m, "Euler", "POL-9", 85m, 30, 50m), (dto.Currency, dto.GrantedLimit, dto.InsuredLimit, dto.InsurerName, dto.PolicyNumber, dto.CoveragePercentage, dto.MaxOverdueDays, dto.OverdueToleranceAmount));
        Assert.Equal(("block_delivery_note", _harness.Today.AddDays(365), "Reviewed", 680m), (dto.ReactionPolicy, dto.ValidTo, dto.Notes, dto.InsuredCover));
    }

    [Fact]
    public async Task SaveLimit_Updates_OnlyTheSentFields()
    {
        _harness.GiveRole(TenantRoles.Admin);
        var customer = _harness.AddCustomer();
        var limit = _harness.AddLimit(customer.Id, 500m);
        limit.Apply(limit.ToTerms() with { InsurerName = "Euler", Notes = "Keep", MaxOverdueDays = 20, ValidTo = _harness.Today.AddDays(90) });
        var command = new SaveCreditLimitCommand(limit.Id)
        {
            GrantedLimit = Set<decimal?>(750m),
            InsurerName = Set<string?>(null),
            MaxOverdueDays = Set<int?>(null),
            ValidTo = Set<DateOnly?>(null),
            ReactionPolicy = Set<string?>("block_order"),
            IsActive = Set<bool?>(true),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal((limit.Id, 750m, null, "Keep", null, null), (dto.Id, dto.GrantedLimit, dto.InsurerName, dto.Notes, dto.MaxOverdueDays, dto.ValidTo));
        Assert.Equal(("block_order", "EUR", customer.Id), (dto.ReactionPolicy, dto.Currency, dto.CustomerId));
        Assert.Equal(750m, Assert.Single(_harness.Receivables.ProfileRepository.Items).CreditLimit);
    }

    [Fact]
    public async Task SaveLimit_UpdatingEveryField_ReplacesThem()
    {
        _harness.GiveRole(TenantRoles.Admin);
        var customer = _harness.AddCustomer();
        var limit = _harness.AddLimit(customer.Id, 500m);
        var command = new SaveCreditLimitCommand(limit.Id)
        {
            Currency = Set<string?>("USD"),
            InsuredLimit = Set<decimal?>(10m),
            PolicyNumber = Set<string?>("P-2"),
            CoveragePercentage = Set<decimal?>(50m),
            OverdueToleranceAmount = Set<decimal?>(5m),
            ValidFrom = Set<DateOnly?>(_harness.Today.AddDays(-60)),
            Notes = Set<string?>("Changed"),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("USD", 10m, "P-2", 50m, 5m, "Changed"), (dto.Currency, dto.InsuredLimit, dto.PolicyNumber, dto.CoveragePercentage, dto.OverdueToleranceAmount, dto.Notes));
        Assert.Equal(_harness.Today.AddDays(-60), dto.ValidFrom);
    }

    [Fact]
    public async Task SaveLimit_OfAnUnknownLimit_IsNotFound()
    {
        _harness.GiveRole(TenantRoles.Admin);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => SaveHandler().Handle(new SaveCreditLimitCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task SaveLimit_ByAUserThatIsNotACreditManager_IsForbidden()
    {
        _harness.GiveRole("sales");
        var command = new SaveCreditLimitCommand { ValidFrom = Set<DateOnly?>(_harness.Today), CustomerId = Set<Guid?>(Guid.NewGuid()) };

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => SaveHandler().Handle(command, CancellationToken.None));

        Assert.Empty(_harness.Receivables.Limits.Added);
    }

    [Fact]
    public Task DeleteLimit_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => DeleteHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task DeleteLimit_RemovesTheLimit()
    {
        _harness.GiveRole(TenantRoles.Accountant);
        var customer = _harness.AddCustomer();
        var limit = _harness.AddLimit(customer.Id);

        var deleted = await DeleteHandler().Handle(new DeleteCreditLimitCommand(limit.Id), CancellationToken.None);

        Assert.True(deleted);
        Assert.Empty(_harness.Receivables.Limits.Items);
    }

    [Fact]
    public async Task DeleteLimit_OfAnUnknownLimit_IsNotFound()
    {
        _harness.GiveRole(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => DeleteHandler().Handle(new DeleteCreditLimitCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task DeleteLimit_ByAUserThatIsNotACreditManager_IsForbidden()
    {
        var customer = _harness.AddCustomer();
        var limit = _harness.AddLimit(customer.Id);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => DeleteHandler().Handle(new DeleteCreditLimitCommand(limit.Id), CancellationToken.None));

        Assert.Single(_harness.Receivables.Limits.Items);
    }

    [Fact]
    public Task GrantOverride_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => GrantHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task GrantOverride_StoresTheOverride()
    {
        _harness.GiveRole(TenantRoles.Owner);
        var customer = _harness.AddCustomer();
        var expiry = _harness.Now.AddDays(7);
        var command = new GrantCreditOverrideCommand(customer.Id)
        {
            Scope = Set<string?>("delivery_note"),
            Reason = Set<string?>("Key account"),
            ExpiresAt = Set<DateTime?>(expiry),
        };

        var dto = await GrantHandler().Handle(command, CancellationToken.None);

        Assert.Equal((customer.Id, "delivery_note", "Key account", _harness.Receivables.UserId, expiry), (dto.CustomerId, dto.Scope, dto.Reason, dto.AuthorizedBy, dto.ExpiresAt));
        Assert.Null(dto.RevokedAt);
    }

    [Fact]
    public async Task GrantOverride_OfAnUnknownCustomer_IsNotFound()
    {
        _harness.GiveRole(TenantRoles.Owner);
        var command = new GrantCreditOverrideCommand(Guid.NewGuid()) { Scope = Set<string?>("all"), Reason = Set<string?>("Key account") };

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => GrantHandler().Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task GrantOverride_ByAUserThatIsNotACreditManager_IsForbidden()
    {
        _harness.GiveRole("sales");
        var customer = _harness.AddCustomer();
        var command = new GrantCreditOverrideCommand(customer.Id) { Scope = Set<string?>("all"), Reason = Set<string?>("Key account") };

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => GrantHandler().Handle(command, CancellationToken.None));

        Assert.Empty(_harness.Receivables.Overrides.Added);
    }

    [Fact]
    public async Task GrantOverride_WithoutAnAuthenticatedUser_IsForbidden()
    {
        _harness.GiveRole(TenantRoles.Owner);
        var customer = _harness.AddCustomer();
        var command = new GrantCreditOverrideCommand(customer.Id) { Scope = Set<string?>("all"), Reason = Set<string?>("Key account") };
        var anonymous = new Mock<ICurrentUserService>();

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            new GrantCreditOverrideCommandHandler(_harness.Receivables.Guard, _harness.Customers, _harness.Service, anonymous.Object).Handle(command, CancellationToken.None));
    }

    [Fact]
    public Task RevokeOverride_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => RevokeHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task RevokeOverride_StampsTheRevocation()
    {
        _harness.GiveRole(TenantRoles.Admin);
        var customer = _harness.AddCustomer();
        var granted = await _harness.Service.GrantOverrideAsync(customer.Id, "order", "Key account", expiresAt: null, Guid.NewGuid(), CancellationToken.None);

        var dto = await RevokeHandler().Handle(new RevokeCreditOverrideCommand(granted.Id) { Reason = Set<string?>("Resolved") }, CancellationToken.None);

        Assert.Equal((granted.Id, "Resolved", _harness.Now), (dto.Id, dto.RevokeReason, dto.RevokedAt));
    }

    [Fact]
    public async Task RevokeOverride_OfARevokedOverride_IsAValidationError()
    {
        _harness.GiveRole(TenantRoles.Admin);
        var customer = _harness.AddCustomer();
        var granted = await _harness.Service.GrantOverrideAsync(customer.Id, "order", "Key account", expiresAt: null, Guid.NewGuid(), CancellationToken.None);
        _ = await RevokeHandler().Handle(new RevokeCreditOverrideCommand(granted.Id), CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => RevokeHandler().Handle(new RevokeCreditOverrideCommand(granted.Id), CancellationToken.None));

        Assert.Equal(["override"], error.Errors.Keys);
    }

    [Fact]
    public async Task RevokeOverride_ByAUserThatIsNotACreditManager_IsForbidden()
    {
        var customer = _harness.AddCustomer();
        var granted = await _harness.Service.GrantOverrideAsync(customer.Id, "order", "Key account", expiresAt: null, Guid.NewGuid(), CancellationToken.None);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => RevokeHandler().Handle(new RevokeCreditOverrideCommand(granted.Id), CancellationToken.None));

        Assert.Null(granted.RevokedAt);
    }

    [Fact]
    public async Task RevokeOverride_WithoutAnAuthenticatedUser_IsForbidden()
    {
        _harness.GiveRole(TenantRoles.Admin);
        var anonymous = new Mock<ICurrentUserService>();
        var handler = new RevokeCreditOverrideCommandHandler(_harness.Receivables.Guard, _harness.Service, anonymous.Object);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new RevokeCreditOverrideCommand(Guid.NewGuid()), CancellationToken.None));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private UpdateCustomerCreditLimitCommandHandler UpdateLimitHandler() => new(_harness.Receivables.Guard, _harness.Receivables.Evaluator, _harness.Receivables.CurrentUser.Object);

    private ReleaseCustomerHoldCommandHandler ReleaseHandler() => new(_harness.Receivables.Guard, _harness.Receivables.Holds, _harness.Receivables.CurrentUser.Object);

    private SaveCreditLimitCommandHandler SaveHandler() => new(_harness.Receivables.Guard, _harness.Service, _harness.Receivables.CurrentUser.Object);

    private DeleteCreditLimitCommandHandler DeleteHandler() => new(_harness.Receivables.Guard, _harness.Service, _harness.Receivables.CurrentUser.Object);

    private GrantCreditOverrideCommandHandler GrantHandler() => new(_harness.Receivables.Guard, _harness.Customers, _harness.Service, _harness.Receivables.CurrentUser.Object);

    private RevokeCreditOverrideCommandHandler RevokeHandler() => new(_harness.Receivables.Guard, _harness.Service, _harness.Receivables.CurrentUser.Object);
}
