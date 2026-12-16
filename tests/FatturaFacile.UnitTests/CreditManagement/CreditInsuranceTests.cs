// <copyright file="CreditInsuranceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using AutoMapper;
using FatturaFacile.Application.CreditManagement;
using FatturaFacile.Application.CreditManagement.Insurance;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.CreditManagement;

/// <summary>The credit insurance policies and covers: their entities, form rules, figures and the rules a cover follows.</summary>
public sealed class CreditInsuranceTests
{
    private static readonly DateOnly Today = new(2026, 6, 30);

    private static readonly Guid Customer = Guid.NewGuid();

    [Fact]
    public void Policy_IsInForceOnItsPeriodWhileActive()
    {
        var policy = Policy();

        Assert.True(policy.IsInForceOn(Today));
        Assert.True(policy.IsInForceOn(policy.StartsOn));
        Assert.True(policy.IsInForceOn(policy.EndsOn));
        Assert.False(policy.IsInForceOn(policy.StartsOn.AddDays(-1)));
        Assert.False(policy.IsInForceOn(policy.EndsOn.AddDays(1)));
        Assert.False(Policy(CreditInsurancePolicyStatuses.Cancelled).IsInForceOn(Today));
    }

    [Fact]
    public void Entities_StartWithTheirDefaults()
    {
        var tenant = Guid.NewGuid();
        var policy = new CreditInsurancePolicy();
        var cover = new CreditInsuranceCover();
        policy.AssignTenant(tenant);
        cover.AssignTenant(tenant);

        Assert.Equal((CreditInsurancePolicyStatuses.Active, "EUR", tenant), (policy.Status, policy.Currency, policy.TenantId));
        Assert.Equal((CreditInsuranceCoverStatuses.Granted, tenant), (cover.Status, cover.TenantId));
        Assert.Equal(["active", "cancelled"], CreditInsurancePolicyStatuses.All);
        Assert.Equal(["requested", "granted", "refused", "withdrawn"], CreditInsuranceCoverStatuses.All);
    }

    [Theory]
    [InlineData("requested", true)]
    [InlineData("granted", true)]
    [InlineData("refused", false)]
    [InlineData("withdrawn", false)]
    [InlineData(null, false)]
    public void CoverStatus_IsLiveWhileRequestedOrGranted(string? status, bool expected) =>
        Assert.Equal(expected, CreditInsuranceCoverStatuses.IsLive(status));

    [Fact]
    public void PolicyForm_RequiresTheMandatoryFields()
    {
        var failures = Validate(new CreateInsurancePolicyCommand());

        Assert.Equal(["coverage_percentage", "currency", "ends_on", "insurer", "policy_number", "starts_on"], failures);
    }

    [Fact]
    public void PolicyForm_RefusesWrongValues()
    {
        var command = ValidPolicy() with
        {
            Insurer = new(new string('i', 161)),
            PolicyNumber = new(new string('p', 81)),
            Currency = new("EU"),
            CoveragePercentage = new(101m),
            MaxTotalCover = new(0m),
            Status = new("done"),
            Notes = new(new string('n', 2001)),
        };

        Assert.Equal(["coverage_percentage", "currency", "insurer", "max_total_cover", "notes", "policy_number", "status"], Validate(command));
        Assert.Equal(["coverage_percentage"], Validate(ValidPolicy() with { CoveragePercentage = new(0m) }));
        Assert.Equal(["currency"], Validate(ValidPolicy() with { Currency = new("EURO") }));
        Assert.Equal(["max_total_cover"], Validate(ValidPolicy() with { MaxTotalCover = new(1_000_000_000_000m) }));
        Assert.Empty(Validate(ValidPolicy() with { MaxTotalCover = new(null), Notes = new(null), Status = new("cancelled") }));
    }

    [Fact]
    public void PolicyChange_ChecksOnlyTheFieldsThatAreSent()
    {
        Assert.Empty(Validate(new UpdateInsurancePolicyCommand()));
        Assert.Empty(Validate(new UpdateInsurancePolicyCommand { Notes = new("Renewed") }));
        Assert.Equal(["ends_on", "insurer"], Validate(new UpdateInsurancePolicyCommand { Insurer = new(null), EndsOn = new(null) }));
        Assert.Equal(["coverage_percentage"], Validate(new UpdateInsurancePolicyCommand { CoveragePercentage = new(150m) }));
    }

    [Fact]
    public void PolicyRules_CopyOnlyTheSentFields()
    {
        var policy = Policy(max: 500m);
        policy.Notes = "Old";

        InsurancePolicyRules.Apply(policy, new UpdateInsurancePolicyCommand { Insurer = new("Atradius"), Currency = new("chf"), CoveragePercentage = new(87.456m) });

        Assert.Equal(("Atradius", "CHF", 87.46m, 500m, "Old"), (policy.Insurer, policy.Currency, policy.CoveragePercentage, policy.MaxTotalCover, policy.Notes));

        InsurancePolicyRules.Apply(policy, new UpdateInsurancePolicyCommand
        {
            PolicyNumber = new("P-2"),
            StartsOn = new(new DateOnly(2026, 1, 1)),
            EndsOn = new(new DateOnly(2026, 12, 31)),
            MaxTotalCover = new(null),
            Notes = new(null),
            Status = new("cancelled"),
        });

        Assert.Equal(("P-2", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), null, null, "cancelled"), (policy.PolicyNumber, policy.StartsOn, policy.EndsOn, policy.MaxTotalCover, policy.Notes, policy.Status));

        InsurancePolicyRules.Apply(policy, new UpdateInsurancePolicyCommand { MaxTotalCover = new(1234.567m) });

        Assert.Equal(1234.57m, policy.MaxTotalCover);
        Assert.Throws<ArgumentNullException>(() => InsurancePolicyRules.Apply(null!, new UpdateInsurancePolicyCommand()));
        Assert.Throws<ArgumentNullException>(() => InsurancePolicyRules.Apply(policy, null!));
        Assert.Throws<ArgumentNullException>(() => InsurancePolicyRules.Check([], null!, Presence.Required));
    }

    [Fact]
    public void PolicyRules_RefuseAPolicyThatDoesNotEndAfterItStarts()
    {
        var policy = Policy();
        InsurancePolicyRules.EnsureDates(policy);
        policy.EndsOn = policy.StartsOn;

        var error = Assert.Throws<FieldRuleViolationException>(() => InsurancePolicyRules.EnsureDates(policy));

        Assert.Equal(("credit_management_insurance_dates", "ends_on"), (error.Code, error.Field));
        Assert.Throws<ArgumentNullException>(() => InsurancePolicyRules.EnsureDates(null!));
    }

    [Fact]
    public void CoverForm_RequiresACustomerAndAnAmountWhenNew()
    {
        Assert.Equal(["customer_id", "insured_limit"], Validate(new CreateInsuranceCoverCommand()));
        Assert.Empty(Validate(new CreateInsuranceCoverCommand { CustomerId = new(Customer), InsuredLimit = new(10m) }));
        Assert.Equal(["insured_limit", "notes", "status"], Validate(new CreateInsuranceCoverCommand
        {
            CustomerId = new(Customer),
            InsuredLimit = new(0m),
            Status = new("done"),
            Notes = new(new string('n', 2001)),
        }));
    }

    [Fact]
    public void CoverForm_RefusesToMoveACoverToAnotherCustomer()
    {
        Assert.Empty(Validate(new UpdateInsuranceCoverCommand()));
        Assert.Equal(["customer_id"], Validate(new UpdateInsuranceCoverCommand { CustomerId = new(Customer) }));
        Assert.Equal(["insured_limit"], Validate(new UpdateInsuranceCoverCommand { InsuredLimit = new(null) }));
        Assert.Throws<ArgumentNullException>(() => InsuranceCoverRules.Check([], null!, Presence.Required));
    }

    [Fact]
    public void CoverRules_GiveAGrantedCoverItsDatesOnce()
    {
        var policy = Policy();
        var granted = Cover(policy.Id, 100m);
        var requested = Cover(policy.Id, 100m, CreditInsuranceCoverStatuses.Requested);
        var dated = Cover(policy.Id, 100m);
        dated.GrantedOn = Today.AddDays(-5);
        dated.ExpiresOn = Today.AddDays(5);

        InsuranceCoverRules.Normalize(granted, policy, Today);
        InsuranceCoverRules.Normalize(requested, policy, Today);
        InsuranceCoverRules.Normalize(dated, policy, Today);

        Assert.Equal((Today, policy.EndsOn), (granted.GrantedOn, granted.ExpiresOn));
        Assert.Equal((null, null), (requested.GrantedOn, requested.ExpiresOn));
        Assert.Equal((Today.AddDays(-5), Today.AddDays(5)), (dated.GrantedOn, dated.ExpiresOn));
        Assert.Throws<ArgumentNullException>(() => InsuranceCoverRules.Normalize(null!, policy, Today));
        Assert.Throws<ArgumentNullException>(() => InsuranceCoverRules.Normalize(granted, null!, Today));
    }

    [Fact]
    public void CoverRules_CopyOnlyTheSentFields()
    {
        var cover = Cover(Guid.NewGuid(), 100m);
        cover.GrantedOn = Today;
        cover.ExpiresOn = Today.AddDays(30);
        cover.Notes = "Old";

        InsuranceCoverRules.Apply(cover, new UpdateInsuranceCoverCommand { InsuredLimit = new(250.555m), Status = new("withdrawn") });

        Assert.Equal((250.56m, "withdrawn", Today, Today.AddDays(30), "Old"), (cover.InsuredLimit, cover.Status, cover.GrantedOn, cover.ExpiresOn, cover.Notes));

        InsuranceCoverRules.Apply(cover, new UpdateInsuranceCoverCommand { GrantedOn = new(null), ExpiresOn = new(null), Notes = new(null) });

        Assert.Equal((null, null, null), (cover.GrantedOn, cover.ExpiresOn, cover.Notes));
        Assert.Throws<ArgumentNullException>(() => InsuranceCoverRules.Apply(null!, new UpdateInsuranceCoverCommand()));
        Assert.Throws<ArgumentNullException>(() => InsuranceCoverRules.Apply(cover, null!));
    }

    [Fact]
    public void ListFilters_MustBeKnownValues()
    {
        var policies = new ListInsurancePoliciesQueryValidator();
        var covers = new ListInsuranceCoversQueryValidator();
        var grid = new GridRequest(page: 1, perPage: 25);

        Assert.Equal("status", Assert.Single(policies.Validate(new ListInsurancePoliciesQuery(grid, "done")).Errors).PropertyName);
        Assert.True(policies.Validate(new ListInsurancePoliciesQuery(grid, "active")).IsValid);
        Assert.True(policies.Validate(new ListInsurancePoliciesQuery(grid, null)).IsValid);
        Assert.Equal(["customer_id", "policy_id", "status"], covers.Validate(new ListInsuranceCoversQuery(grid, "x", "y", "z")).Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(covers.Validate(new ListInsuranceCoversQuery(grid, Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), "granted")).IsValid);
        Assert.True(covers.Validate(new ListInsuranceCoversQuery(grid, null, null, null)).IsValid);
    }

    [Fact]
    public void MappingProfile_MapsPoliciesAndCovers()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<CreditManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var policy = Policy(max: 900m);
        var cover = Cover(policy.Id, 400m);
        cover.ExpiresOn = policy.EndsOn;

        var policyDto = mapper.Map<InsurancePolicyDto>(policy);
        var coverDto = mapper.Map<InsuranceCoverDto>(cover);

        Assert.Equal((policy.Id, "Euler", 900m, 90m, 0m, false), (policyDto.Id, policyDto.Insurer, policyDto.MaxTotalCover, policyDto.CoveragePercentage, policyDto.GrantedTotal, policyDto.IsInForce));
        Assert.Equal((policy.Id, 400m, policy.EndsOn), (coverDto.PolicyId, coverDto.InsuredLimit, coverDto.ExpiresOn));
        Assert.Null(coverDto.CustomerName);
    }

    [Fact]
    public void Registration_AddsTheInsuranceServices()
    {
        var services = new ServiceCollection();

        var returned = services.AddCreditInsurance();

        Assert.Same(services, returned);
        Assert.Contains(services, d => d.ServiceType == typeof(CreditInsuranceLedger));
        Assert.Contains(services, d => d.ServiceType == typeof(InsurancePresenter));
        Assert.Throws<ArgumentNullException>(() => CreditInsuranceRegistration.AddCreditInsurance(null!));
    }

    [Fact]
    public async Task Ledger_AddsUpTheGrantedCovers()
    {
        var policy = Policy();
        var other = Policy();
        var first = Cover(policy.Id, 100m);
        var second = Cover(policy.Id, 50.5m);
        var refused = Cover(policy.Id, 70m, CreditInsuranceCoverStatuses.Refused);
        var elsewhere = Cover(other.Id, 30m);
        var ledger = Ledger([policy, other], [first, second, refused, elsewhere]);

        var all = await ledger.GrantedTotalAsync(policy.Id, exceptCoverId: null, CancellationToken.None);
        var without = await ledger.GrantedTotalAsync(policy.Id, first.Id, CancellationToken.None);
        var totals = await ledger.GrantedTotalsAsync([policy.Id, other.Id, Guid.NewGuid()], CancellationToken.None);
        var none = await ledger.GrantedTotalsAsync([], CancellationToken.None);

        Assert.Equal((150.5m, 50.5m), (all, without));
        Assert.Equal((150.5m, 30m, 2), (totals[policy.Id], totals[other.Id], totals.Count));
        Assert.Empty(none);
        await Assert.ThrowsAsync<ArgumentNullException>(() => ledger.GrantedTotalsAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Ledger_InsuredLimit_CountsGrantedUnexpiredCoversUnderPoliciesInForce()
    {
        var live = Policy();
        var ended = Policy(start: Today.AddMonths(-12), end: Today.AddDays(-1));
        var cancelled = Policy(CreditInsurancePolicyStatuses.Cancelled);
        var other = Guid.NewGuid();
        var covers = new List<CreditInsuranceCover>
        {
            Cover(live.Id, 100m, customer: Customer),
            Cover(live.Id, 25m, customer: Customer, expires: Today),
            Cover(live.Id, 999m, customer: Customer, expires: Today.AddDays(-1)),
            Cover(live.Id, 888m, CreditInsuranceCoverStatuses.Requested, customer: Customer),
            Cover(ended.Id, 777m, customer: Customer),
            Cover(cancelled.Id, 666m, customer: Customer),
            Cover(live.Id, 40m, customer: other),
        };
        var ledger = Ledger([live, ended, cancelled], covers);

        var limits = await ledger.InsuredLimitsAsync([Customer, other, Guid.NewGuid()], Today, CancellationToken.None);
        var nobody = await ledger.InsuredLimitsAsync([], Today, CancellationToken.None);

        Assert.Equal((125m, 40m, 2), (limits[Customer], limits[other], limits.Count));
        Assert.Empty(nobody);
        await Assert.ThrowsAsync<ArgumentNullException>(() => ledger.InsuredLimitsAsync(null!, Today, CancellationToken.None));
    }

    [Fact]
    public async Task Ledger_Dashboard_CountsThePoliciesInForceAndWhatIsInsuredUnderThem()
    {
        var soon = Policy(end: Today.AddDays(30));
        var later = Policy(end: Today.AddDays(31));
        var cancelled = Policy(CreditInsurancePolicyStatuses.Cancelled);
        var future = Policy(start: Today.AddDays(1));
        var ledger = Ledger(
            [soon, later, cancelled, future],
            [Cover(soon.Id, 100m), Cover(later.Id, 50m), Cover(cancelled.Id, 900m), Cover(later.Id, 5m, CreditInsuranceCoverStatuses.Requested)]);

        var block = await ledger.DashboardAsync(Today, CancellationToken.None);
        var empty = await Ledger([], []).DashboardAsync(Today, CancellationToken.None);

        Assert.Equal((2, 150m, 1), (block.ActivePolicies, block.InsuredTotal, block.ExpiringWithin30Days));
        Assert.Equal((0, 0m, 0), (empty.ActivePolicies, empty.InsuredTotal, empty.ExpiringWithin30Days));
    }

    [Fact]
    public async Task Ledger_RefusesACoverUnderAPolicyThatIsNotInForce()
    {
        var policy = Policy(CreditInsurancePolicyStatuses.Cancelled);
        var ledger = Ledger([policy], []);

        await AssertRuleAsync(ledger, policy, Cover(policy.Id, 10m), "credit_management_insurance_policy_not_active");
        await ledger.EnsureCoverAllowedAsync(policy, Cover(policy.Id, 10m, CreditInsuranceCoverStatuses.Refused), Today, CancellationToken.None);
        await Assert.ThrowsAsync<ArgumentNullException>(() => ledger.EnsureCoverAllowedAsync(null!, Cover(policy.Id, 1m), Today, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => ledger.EnsureCoverAllowedAsync(policy, null!, Today, CancellationToken.None));
    }

    [Fact]
    public async Task Ledger_RefusesACoverThatOutlastsItsPolicy()
    {
        var policy = Policy();
        var ledger = Ledger([policy], []);
        var tooLong = Cover(policy.Id, 10m, expires: policy.EndsOn.AddDays(1));
        var justRight = Cover(policy.Id, 10m, expires: policy.EndsOn);

        await AssertRuleAsync(ledger, policy, tooLong, "credit_management_insurance_period");
        await ledger.EnsureCoverAllowedAsync(policy, justRight, Today, CancellationToken.None);
    }

    [Fact]
    public async Task Ledger_RefusesASecondLiveCoverOnTheSameCustomer()
    {
        var policy = Policy();
        var existing = Cover(policy.Id, 10m, CreditInsuranceCoverStatuses.Requested, customer: Customer);
        var withdrawn = Cover(policy.Id, 10m, CreditInsuranceCoverStatuses.Withdrawn, customer: Guid.NewGuid());
        var ledger = Ledger([policy], [existing, withdrawn]);

        await AssertRuleAsync(ledger, policy, Cover(policy.Id, 5m, customer: Customer), "credit_management_insurance_duplicate");
        await ledger.EnsureCoverAllowedAsync(policy, existing, Today, CancellationToken.None);
        await ledger.EnsureCoverAllowedAsync(policy, Cover(policy.Id, 5m, customer: withdrawn.CustomerId), Today, CancellationToken.None);
        await ledger.EnsureCoverAllowedAsync(policy, Cover(policy.Id, 5m, customer: Guid.NewGuid()), Today, CancellationToken.None);
    }

    [Fact]
    public async Task Ledger_KeepsTheGrantedCoversWithinTheTotalCover()
    {
        var policy = Policy(max: 100m);
        var granted = Cover(policy.Id, 60m);
        var ledger = Ledger([policy], [granted]);

        var error = await AssertRuleAsync(ledger, policy, Cover(policy.Id, 50m), "credit_management_insurance_total_exceeded");
        await ledger.EnsureCoverAllowedAsync(policy, Cover(policy.Id, 40m), Today, CancellationToken.None);
        await ledger.EnsureCoverAllowedAsync(policy, Cover(policy.Id, 500m, CreditInsuranceCoverStatuses.Requested), Today, CancellationToken.None);

        Assert.Equal("insured_limit", error.Field);
        Assert.Equal("60.00", error.Parameters!["granted"]);
    }

    [Fact]
    public async Task Ledger_EnsuresTheTotalCoverIsNotUnderTheGrantedCovers()
    {
        var policy = Policy(max: 100m);
        var ledger = Ledger([policy], [Cover(policy.Id, 80m), Cover(policy.Id, 30m)]);
        var unlimited = Policy();
        policy.MaxTotalCover = 110m;

        await ledger.EnsureTotalCoverAsync(policy, CancellationToken.None);
        await ledger.EnsureTotalCoverAsync(unlimited, CancellationToken.None);
        policy.MaxTotalCover = 109m;
        var error = await Assert.ThrowsAsync<FieldRuleViolationException>(() => ledger.EnsureTotalCoverAsync(policy, CancellationToken.None));

        Assert.Equal(("credit_management_insurance_total_exceeded", "max_total_cover"), (error.Code, error.Field));
        await Assert.ThrowsAsync<ArgumentNullException>(() => ledger.EnsureTotalCoverAsync(null!, CancellationToken.None));
    }

    private static async Task<FieldRuleViolationException> AssertRuleAsync(CreditInsuranceLedger ledger, CreditInsurancePolicy policy, CreditInsuranceCover cover, string code)
    {
        var error = await Assert.ThrowsAsync<FieldRuleViolationException>(() => ledger.EnsureCoverAllowedAsync(policy, cover, Today, CancellationToken.None));
        Assert.Equal(code, error.Code);
        return error;
    }

    private static List<string> Validate<T>(T command)
        where T : class
    {
        var result = command switch
        {
            CreateInsurancePolicyCommand create => new CreateInsurancePolicyCommandValidator().Validate(create),
            UpdateInsurancePolicyCommand update => new UpdateInsurancePolicyCommandValidator().Validate(update),
            CreateInsuranceCoverCommand create => new CreateInsuranceCoverCommandValidator().Validate(create),
            UpdateInsuranceCoverCommand update => new UpdateInsuranceCoverCommandValidator().Validate(update),
            _ => throw new InvalidOperationException("Unknown command."),
        };
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
    }

    private static CreateInsurancePolicyCommand ValidPolicy() => new()
    {
        Insurer = new("Euler Hermes"),
        PolicyNumber = new("POL-1"),
        StartsOn = new(Today),
        EndsOn = new(Today.AddYears(1)),
        Currency = new("EUR"),
        CoveragePercentage = new(90m),
    };

    private static CreditInsurancePolicy Policy(string status = CreditInsurancePolicyStatuses.Active, DateOnly? start = null, DateOnly? end = null, decimal? max = null) => new()
    {
        Insurer = "Euler",
        PolicyNumber = "P-1",
        StartsOn = start ?? Today.AddMonths(-1),
        EndsOn = end ?? Today.AddMonths(11),
        Currency = "EUR",
        CoveragePercentage = 90m,
        MaxTotalCover = max,
        Status = status,
    };

    private static CreditInsuranceCover Cover(Guid policyId, decimal limit, string status = CreditInsuranceCoverStatuses.Granted, Guid? customer = null, DateOnly? expires = null) => new()
    {
        PolicyId = policyId,
        CustomerId = customer ?? Guid.NewGuid(),
        InsuredLimit = limit,
        Status = status,
        ExpiresOn = expires,
    };

    private static CreditInsuranceLedger Ledger(List<CreditInsurancePolicy> policies, List<CreditInsuranceCover> covers) =>
        new(Repository(policies).Object, Repository(covers).Object);

    private static IReadOnlyList<T> Filter<T>(List<T> rows, Expression<Func<T, bool>>? predicate) =>
        predicate is null ? [.. rows] : [.. rows.Where(predicate.Compile())];

    private static Mock<IRepository<T>> Repository<T>(List<T> rows)
        where T : class, IEntity
    {
        var repository = new Mock<IRepository<T>>();
        _ = repository
            .Setup(r => r.ListAsync(It.IsAny<Expression<Func<T, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<T, bool>>? predicate, CancellationToken _) => Filter(rows, predicate));
        return repository;
    }
}
