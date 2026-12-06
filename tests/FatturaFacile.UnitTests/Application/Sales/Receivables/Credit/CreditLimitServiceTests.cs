// <copyright file="CreditLimitServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Credit;

public sealed class CreditLimitServiceTests
{
    private readonly CreditManagementHarness _harness = new();

    [Fact]
    public async Task Create_ClosesTheOpenEndedLimitTheDayBeforeAndKeepsTheProfileInLine()
    {
        var customer = _harness.AddCustomer();
        var previous = _harness.AddLimit(customer.Id, 500m, from: _harness.Today.AddDays(-100));

        var created = await _harness.Service.CreateAsync(customer.Id, _harness.Terms(2000m, _harness.Today), Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(_harness.Today.AddDays(-1), previous.ValidTo);
        Assert.Equal((customer.Id, 2000m, _harness.Today, true), (created.CustomerId, created.GrantedLimit, created.ValidFrom, created.IsActive));
        Assert.Contains(created, _harness.Receivables.Limits.Added);
        Assert.Equal(2000m, Assert.Single(_harness.Receivables.ProfileRepository.Items).CreditLimit);
    }

    [Fact]
    public async Task Create_LeavesTheLimitsItDoesNotReplaceAlone()
    {
        var customer = _harness.AddCustomer();
        var other = _harness.AddCustomer("Other");
        var later = _harness.AddLimit(customer.Id, from: _harness.Today.AddDays(10));
        var inactive = _harness.AddLimit(customer.Id, from: _harness.Today.AddDays(-50), active: false);
        var ended = _harness.AddLimit(customer.Id, from: _harness.Today.AddDays(-90), to: _harness.Today.AddDays(-20));
        var foreign = _harness.AddLimit(other.Id, from: _harness.Today.AddDays(-50));

        _ = await _harness.Service.CreateAsync(customer.Id, _harness.Terms(from: _harness.Today), userId: null, CancellationToken.None);

        Assert.Null(later.ValidTo);
        Assert.Null(inactive.ValidTo);
        Assert.Equal(_harness.Today.AddDays(-20), ended.ValidTo);
        Assert.Null(foreign.ValidTo);
    }

    [Fact]
    public async Task Create_WithAFutureStart_KeepsTheProfileOnTheLimitInForce()
    {
        var customer = _harness.AddCustomer();
        _ = _harness.AddLimit(customer.Id, 700m, from: _harness.Today.AddDays(-10));

        _ = await _harness.Service.CreateAsync(customer.Id, _harness.Terms(9000m, _harness.Today.AddDays(30)), Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(700m, Assert.Single(_harness.Receivables.ProfileRepository.Items).CreditLimit);
    }

    [Fact]
    public async Task Create_KeepsEveryTerm()
    {
        var customer = _harness.AddCustomer();
        var terms = new CreditLimitTerms("chf", 1500m, 800m, "Euler", "POL-1", 90m, 45, 25m, CreditReactionPolicy.BlockOrder, _harness.Today, _harness.Today.AddDays(200), IsActive: true, "Quarterly review");

        var created = await _harness.Service.CreateAsync(customer.Id, terms, Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(
            ("CHF", 1500m, 800m, "Euler", "POL-1", 90m, 45, 25m, "block_order", _harness.Today.AddDays(200), "Quarterly review"),
            (created.Currency, created.GrantedLimit, created.InsuredLimit, created.InsurerName, created.PolicyNumber, created.CoveragePercentage, created.MaxOverdueDays, created.OverdueToleranceAmount, created.ReactionPolicy, created.ValidTo, created.Notes));
    }

    [Fact]
    public async Task Create_WithAnInconsistentPeriodAndInsurance_ReportsBothFields()
    {
        var customer = _harness.AddCustomer();
        var terms = _harness.Terms(from: _harness.Today, to: _harness.Today.AddDays(-1), insured: 100m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.CreateAsync(customer.Id, terms, userId: null, CancellationToken.None));

        Assert.Equal(["policy_number", "valid_to"], error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Empty(_harness.Receivables.Limits.Added);
    }

    [Fact]
    public async Task Create_WithAnInsuredLimitAndAnInsurerOrAPolicy_IsConsistent()
    {
        var customer = _harness.AddCustomer();

        var withPolicy = await _harness.Service.CreateAsync(customer.Id, _harness.Terms(insured: 10m, policy: "P-1"), userId: null, CancellationToken.None);
        var withInsurer = await _harness.Service.CreateAsync(customer.Id, _harness.Terms(insured: 10m, insurer: "Euler"), userId: null, CancellationToken.None);

        Assert.Equal(10m, withPolicy.InsuredLimit);
        Assert.Equal("Euler", withInsurer.InsurerName);
    }

    [Fact]
    public async Task Create_WithAPeriodEndingOnItsStart_IsConsistent()
    {
        var customer = _harness.AddCustomer();

        var created = await _harness.Service.CreateAsync(customer.Id, _harness.Terms(from: _harness.Today, to: _harness.Today), userId: null, CancellationToken.None);

        Assert.Equal(_harness.Today, created.ValidTo);
    }

    [Fact]
    public Task Create_WithoutTerms_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service.CreateAsync(Guid.NewGuid(), null!, userId: null, CancellationToken.None));

    [Fact]
    public async Task Update_AppliesTheAmendmentAndKeepsTheProfileInLine()
    {
        var customer = _harness.AddCustomer();
        var limit = _harness.AddLimit(customer.Id, 500m);

        var updated = await _harness.Service.UpdateAsync(limit.Id, current => current with { GrantedLimit = 650m, Notes = "Raised" }, Guid.NewGuid(), CancellationToken.None);

        Assert.Same(limit, updated);
        Assert.Equal((650m, "Raised"), (limit.GrantedLimit, limit.Notes));
        Assert.Equal(650m, Assert.Single(_harness.Receivables.ProfileRepository.Items).CreditLimit);
    }

    [Fact]
    public async Task Update_DeactivatingTheLimitInForce_ResetsTheProfileLimit()
    {
        var customer = _harness.AddCustomer();
        var limit = _harness.AddLimit(customer.Id, 500m);

        _ = await _harness.Service.UpdateAsync(limit.Id, current => current with { IsActive = false }, userId: null, CancellationToken.None);

        Assert.Equal(0m, Assert.Single(_harness.Receivables.ProfileRepository.Items).CreditLimit);
    }

    [Fact]
    public async Task Update_WithAnInconsistentMerge_ReportsTheField()
    {
        var customer = _harness.AddCustomer();
        var limit = _harness.AddLimit(customer.Id, from: _harness.Today.AddDays(-5));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.Service.UpdateAsync(limit.Id, current => current with { ValidTo = _harness.Today.AddDays(-10) }, userId: null, CancellationToken.None));

        Assert.Equal(["valid_to"], error.Errors.Keys);
        Assert.Null(limit.ValidTo);
    }

    [Fact]
    public Task Update_OfAnUnknownLimit_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Service.UpdateAsync(Guid.NewGuid(), current => current, userId: null, CancellationToken.None));

    [Fact]
    public Task Update_WithoutAnAmendment_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service.UpdateAsync(Guid.NewGuid(), null!, userId: null, CancellationToken.None));

    [Fact]
    public async Task Delete_RemovesTheLimitAndFallsBackToTheOneStillInForce()
    {
        var customer = _harness.AddCustomer();
        var older = _harness.AddLimit(customer.Id, 300m, from: _harness.Today.AddDays(-200));
        var newer = _harness.AddLimit(customer.Id, 900m, from: _harness.Today.AddDays(-10));

        await _harness.Service.DeleteAsync(newer.Id, Guid.NewGuid(), CancellationToken.None);

        Assert.Equal([older], _harness.Receivables.Limits.Items);
        Assert.Equal(300m, Assert.Single(_harness.Receivables.ProfileRepository.Items).CreditLimit);
    }

    [Fact]
    public async Task Delete_OfTheLastLimit_ResetsTheProfileLimit()
    {
        var customer = _harness.AddCustomer();
        var limit = _harness.AddLimit(customer.Id, 300m);

        await _harness.Service.DeleteAsync(limit.Id, userId: null, CancellationToken.None);

        Assert.Empty(_harness.Receivables.Limits.Items);
        Assert.Equal(0m, Assert.Single(_harness.Receivables.ProfileRepository.Items).CreditLimit);
    }

    [Fact]
    public Task Delete_OfAnUnknownLimit_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Service.DeleteAsync(Guid.NewGuid(), userId: null, CancellationToken.None));

    [Fact]
    public async Task GrantOverride_StoresTheAuditedOverride()
    {
        var customer = _harness.AddCustomer();
        var user = Guid.NewGuid();
        var expiry = _harness.Now.AddDays(3);

        var granted = await _harness.Service.GrantOverrideAsync(customer.Id, "order", "Strategic customer", expiry, user, CancellationToken.None);

        Assert.Contains(granted, _harness.Receivables.Overrides.Added);
        Assert.Equal((customer.Id, "order", "Strategic customer", user, expiry), (granted.CustomerId, granted.Scope, granted.Reason, granted.AuthorizedBy, granted.ExpiresAt));
        Assert.Null(granted.RevokedAt);
    }

    [Fact]
    public async Task GrantOverride_WithoutExpiry_NeverEnds()
    {
        var customer = _harness.AddCustomer();

        var granted = await _harness.Service.GrantOverrideAsync(customer.Id, "all", "Open ended", expiresAt: null, Guid.NewGuid(), CancellationToken.None);

        Assert.Null(granted.ExpiresAt);
    }

    [Fact]
    public async Task GrantOverride_WithAnExpiryInThePast_IsRefused()
    {
        var customer = _harness.AddCustomer();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.Service.GrantOverrideAsync(customer.Id, "order", "Too late", _harness.Now, Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(["expires_at"], error.Errors.Keys);
        Assert.Empty(_harness.Receivables.Overrides.Added);
    }

    [Fact]
    public async Task RevokeOverride_StampsTheRevocation()
    {
        var customer = _harness.AddCustomer();
        var granted = await _harness.Service.GrantOverrideAsync(customer.Id, "order", "Strategic customer", expiresAt: null, Guid.NewGuid(), CancellationToken.None);
        var user = Guid.NewGuid();

        var revoked = await _harness.Service.RevokeOverrideAsync(granted.Id, user, "No longer needed", CancellationToken.None);

        Assert.Same(granted, revoked);
        Assert.Equal((_harness.Now, user, "No longer needed"), (revoked.RevokedAt, revoked.RevokedBy, revoked.RevokeReason));
    }

    [Fact]
    public async Task RevokeOverride_ThatIsAlreadyRevoked_IsRefused()
    {
        var customer = _harness.AddCustomer();
        var granted = await _harness.Service.GrantOverrideAsync(customer.Id, "order", "Strategic customer", expiresAt: null, Guid.NewGuid(), CancellationToken.None);
        _ = await _harness.Service.RevokeOverrideAsync(granted.Id, Guid.NewGuid(), reason: null, CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.RevokeOverrideAsync(granted.Id, Guid.NewGuid(), reason: null, CancellationToken.None));

        Assert.Equal(["override"], error.Errors.Keys);
    }

    [Fact]
    public Task RevokeOverride_OfAnUnknownOverride_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Service.RevokeOverrideAsync(Guid.NewGuid(), Guid.NewGuid(), reason: null, CancellationToken.None));
}
