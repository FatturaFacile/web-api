// <copyright file="AnalyticalFormsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.Json;
using FatturaFacile.Application.AnalyticalAccounting.Centers;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Rules;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.AnalyticalAccounting;

/// <summary>The rules of the center and derivation rule forms and the copy of their fields.</summary>
public sealed class AnalyticalFormsTests
{
    [Fact]
    public void CenterForm_IsRefused_WhenRequiredFieldsAreMissing()
    {
        var failures = new List<ValidationFailure>();

        CenterRules.Check(failures, new CreateCenterCommand(), Presence.Required);

        Assert.Equal(["code", "name", "center_type", "category"], failures.Select(f => f.PropertyName));
    }

    [Fact]
    public void CenterForm_IsRefused_WhenValuesAreOutOfRange()
    {
        var failures = new List<ValidationFailure>();
        var form = new CreateCenterCommand
        {
            Code = Some(new string('c', 41)),
            Name = Some(new string('n', 161)),
            CenterType = Some("TEAM"),
            Category = Some("OTHER"),
            ManagerName = Some(new string('m', 161)),
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 5, 1)),
            ValidTo = new Optional<DateOnly?>(new DateOnly(2027, 4, 1)),
            DefaultCostElementType = Some("MISC"),
            NameTranslations = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["it"] = new string('t', 161), ["de"] = null, ["fr"] = "ok" }),
        };

        CenterRules.Check(failures, form, Presence.Required);

        Assert.Equal(["code", "name", "center_type", "category", "manager_name", "valid_to", "default_cost_element_type", "name_translations.it", "name_translations.de"], failures.Select(f => f.PropertyName));
    }

    [Fact]
    public void CenterForm_AllowsAnEmptyChange_AndAFullOne()
    {
        var empty = new List<ValidationFailure>();
        var full = new List<ValidationFailure>();

        CenterRules.Check(empty, new UpdateCenterCommand(), Presence.RequiredWhenSent);
        CenterRules.Check(full, FullForm(), Presence.Required);

        Assert.Empty(empty);
        Assert.Empty(full);
        Assert.Throws<ArgumentNullException>(() => CenterRules.Check(empty, body: null!, Presence.Required));
    }

    [Fact]
    public async Task CenterLookups_ReportATakenCodeAndUnknownCenters()
    {
        var self = Guid.CreateVersion7();
        var failures = new List<ValidationFailure>();
        var form = new CreateCenterCommand
        {
            Code = Some("A"),
            ParentId = new Optional<Guid?>(self),
            DefaultProfitCenterId = new Optional<Guid?>(Guid.CreateVersion7()),
        };

        await CenterRules.CheckLookupsAsync(failures, form, self, Lookups(exists: false, taken: true), CancellationToken.None);

        Assert.Equal(["code", "parent_id", "default_profit_center_id"], failures.Select(f => f.PropertyName));
    }

    [Fact]
    public async Task CenterLookups_AcceptKnownCentersAndFreeCodes()
    {
        var failures = new List<ValidationFailure>();
        var form = new CreateCenterCommand
        {
            Code = Some("A"),
            ParentId = new Optional<Guid?>(Guid.CreateVersion7()),
            DefaultProfitCenterId = new Optional<Guid?>(Guid.CreateVersion7()),
        };

        await CenterRules.CheckLookupsAsync(failures, form, selfId: null, Lookups(exists: true, taken: false), CancellationToken.None);
        await CenterRules.CheckLookupsAsync(failures, new CreateCenterCommand(), selfId: null, Lookups(exists: false, taken: true), CancellationToken.None);
        await CenterRules.CheckLookupsAsync(failures, new CreateCenterCommand { Code = Some(string.Empty) }, selfId: null, Lookups(exists: false, taken: true), CancellationToken.None);

        Assert.Empty(failures);
        await Assert.ThrowsAsync<ArgumentNullException>(() => CenterRules.CheckLookupsAsync(failures, body: null!, selfId: null, Lookups(true, false), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => CenterRules.CheckLookupsAsync(failures, form, selfId: null, lookups: null!, CancellationToken.None));
    }

    [Fact]
    public void CenterApply_CopiesOnlyWhatWasSent()
    {
        var center = new AnalyticalCenter { Code = "OLD", Name = "Old", IsActive = true, CenterType = "COST_CENTER", ManagerName = "Keep" };

        CenterRules.Apply(center, new UpdateCenterCommand { Name = Some("New") });
        var untouched = (center.Code, center.Name, center.IsActive, center.ManagerName);
        CenterRules.Apply(center, FullForm());

        Assert.Equal(("OLD", "New", true, "Keep"), untouched);
        Assert.Equal(("C1", "Name", "PROFIT_CENTER", "PROFIT", false, "Boss"), (center.Code, center.Name, center.CenterType, center.Category, center.IsActive, center.ManagerName));
        Assert.Equal((new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), "REVENUE"), (center.ValidFrom, center.ValidTo, center.DefaultCostElementType));
        Assert.Equal(/*lang=json,strict*/ """{"it":"Nome"}""", center.NameTranslationsJson);
        Assert.Equal(/*lang=json,strict*/ """{"a":1}""", center.MetadataJson);
        Assert.NotNull(center.ParentId);
        Assert.NotNull(center.ManagerUserId);
        Assert.NotNull(center.DefaultProjectId);
        Assert.NotNull(center.DefaultProductLineId);
        Assert.NotNull(center.DefaultProfitCenterId);

        CenterRules.Apply(center, new UpdateCenterCommand { ParentId = new Optional<Guid?>(value: null), ManagerName = Some(null), ValidTo = new Optional<DateOnly?>(value: null), Metadata = new Optional<JsonElement?>(value: null) });
        Assert.Null(center.ParentId);
        Assert.Null(center.ManagerName);
        Assert.Null(center.ValidTo);
        Assert.Null(center.MetadataJson);
        Assert.Throws<ArgumentNullException>(() => CenterRules.Apply(center, body: null!));
        Assert.Throws<ArgumentNullException>(() => CenterRules.Apply(center: null!, new UpdateCenterCommand()));
    }

    [Fact]
    public void RuleForm_NeedsACriterionAndATarget()
    {
        var failures = new List<ValidationFailure>();

        RuleRules.Check(failures, new CreateRuleCommand());
        RuleRules.Check(failures, new CreateRuleCommand { Name = Some("N"), Priority = new Optional<int?>(1), JournalType = Some(string.Empty), CostElementType = Some(string.Empty) });

        // The HTTP reader turns empty strings into null; given directly, an empty element type is not one of the known ones
        Assert.Equal(["name", "priority", "criteria", "targets", "cost_element_type", "criteria", "targets"], failures.Select(f => f.PropertyName));
    }

    [Fact]
    public void RuleForm_IsRefused_WhenValuesAreOutOfRange()
    {
        var failures = new List<ValidationFailure>();
        var form = new CreateRuleCommand
        {
            Name = Some(new string('n', 161)),
            Priority = new Optional<int?>(100_001),
            JournalType = Some(new string('j', 41)),
            CounterpartyType = Some("partner"),
            CostElementType = Some("MISC"),
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 5, 1)),
            ValidTo = new Optional<DateOnly?>(new DateOnly(2027, 4, 1)),
        };

        RuleRules.Check(failures, form);

        Assert.Equal(["name", "priority", "valid_to", "journal_type", "counterparty_type", "cost_element_type"], failures.Select(f => f.PropertyName));
    }

    [Theory]
    [InlineData("cause")]
    [InlineData("product")]
    [InlineData("category")]
    [InlineData("account")]
    [InlineData("counterparty")]
    [InlineData("type")]
    public void RuleForm_AcceptsEachCriterion(string criterion)
    {
        var failures = new List<ValidationFailure>();
        var form = new CreateRuleCommand
        {
            Name = Some("N"),
            Priority = new Optional<int?>(0),
            CostCenterId = new Optional<Guid?>(Guid.CreateVersion7()),
            AccountingCauseId = Is(criterion, "cause") ? new Optional<Guid?>(Guid.CreateVersion7()) : default,
            ProductId = Is(criterion, "product") ? new Optional<Guid?>(Guid.CreateVersion7()) : default,
            ProductCategoryId = Is(criterion, "category") ? new Optional<Guid?>(Guid.CreateVersion7()) : default,
            AccountId = Is(criterion, "account") ? new Optional<Guid?>(Guid.CreateVersion7()) : default,
            CounterpartyId = Is(criterion, "counterparty") ? new Optional<Guid?>(Guid.CreateVersion7()) : default,
            CounterpartyType = Is(criterion, "type") ? Some("employee") : default,
        };

        RuleRules.Check(failures, form);

        Assert.Empty(failures);
    }

    [Theory]
    [InlineData("profit")]
    [InlineData("project")]
    [InlineData("line")]
    [InlineData("element")]
    public void RuleForm_AcceptsEachTarget(string target)
    {
        var failures = new List<ValidationFailure>();
        var form = new CreateRuleCommand
        {
            Name = Some("N"),
            Priority = new Optional<int?>(5),
            JournalType = Some("GL"),
            ProfitCenterId = Is(target, "profit") ? new Optional<Guid?>(Guid.CreateVersion7()) : default,
            ProjectId = Is(target, "project") ? new Optional<Guid?>(Guid.CreateVersion7()) : default,
            ProductLineId = Is(target, "line") ? new Optional<Guid?>(Guid.CreateVersion7()) : default,
            CostElementType = Is(target, "element") ? Some("REVENUE") : default,
        };

        RuleRules.Check(failures, form);

        Assert.Empty(failures);
        Assert.Throws<ArgumentNullException>(() => RuleRules.Check(failures, body: null!));
    }

    [Fact]
    public async Task RuleLookups_ReportUnknownCenters()
    {
        var failures = new List<ValidationFailure>();
        var form = new CreateRuleCommand { CostCenterId = new Optional<Guid?>(Guid.CreateVersion7()), ProfitCenterId = new Optional<Guid?>(Guid.CreateVersion7()) };

        await RuleRules.CheckLookupsAsync(failures, form, Lookups(exists: false, taken: false), CancellationToken.None);
        var unknown = failures.ConvertAll(f => f.PropertyName);
        failures.Clear();
        await RuleRules.CheckLookupsAsync(failures, form, Lookups(exists: true, taken: false), CancellationToken.None);
        await RuleRules.CheckLookupsAsync(failures, new CreateRuleCommand(), Lookups(exists: false, taken: false), CancellationToken.None);

        Assert.Equal(["cost_center_id", "profit_center_id"], unknown);
        Assert.Empty(failures);
        await Assert.ThrowsAsync<ArgumentNullException>(() => RuleRules.CheckLookupsAsync(failures, body: null!, Lookups(true, false), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => RuleRules.CheckLookupsAsync(failures, form, lookups: null!, CancellationToken.None));
    }

    [Fact]
    public void RuleApply_CopiesEveryFieldThatWasSent()
    {
        var rule = new AnalyticalDerivationRule();
        var ids = Enumerable.Range(0, 9).Select(_ => Guid.CreateVersion7()).ToArray();

        RuleRules.Apply(rule, new CreateRuleCommand
        {
            Name = Some("Rent"),
            Priority = new Optional<int?>(7),
            IsActive = new Optional<bool?>(false),
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
            ValidTo = new Optional<DateOnly?>(new DateOnly(2027, 12, 31)),
            AccountingCauseId = new Optional<Guid?>(ids[0]),
            JournalType = Some("GL"),
            ProductId = new Optional<Guid?>(ids[1]),
            ProductCategoryId = new Optional<Guid?>(ids[2]),
            AccountId = new Optional<Guid?>(ids[3]),
            CounterpartyType = Some("customer"),
            CounterpartyId = new Optional<Guid?>(ids[4]),
            CostCenterId = new Optional<Guid?>(ids[5]),
            ProfitCenterId = new Optional<Guid?>(ids[6]),
            ProjectId = new Optional<Guid?>(ids[7]),
            ProductLineId = new Optional<Guid?>(ids[8]),
            CostElementType = Some("REVENUE"),
        });

        Assert.Equal(("Rent", 7, false, "GL", "customer", "REVENUE"), (rule.Name, rule.Priority, rule.IsActive, rule.JournalType, rule.CounterpartyType, rule.CostElementType));
        Assert.Equal(ids, new[] { rule.AccountingCauseId, rule.ProductId, rule.ProductCategoryId, rule.AccountId, rule.CounterpartyId, rule.CostCenterId, rule.ProfitCenterId, rule.ProjectId, rule.ProductLineId }.Select(i => i!.Value));
        Assert.Equal((new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31)), (rule.ValidFrom, rule.ValidTo));

        RuleRules.Apply(rule, new UpdateRuleCommand { Name = Some("Rent 2"), Priority = new Optional<int?>(8) });
        Assert.Equal(("Rent 2", 8, false, "GL"), (rule.Name, rule.Priority, rule.IsActive, rule.JournalType));
        Assert.Throws<ArgumentNullException>(() => RuleRules.Apply(rule: null!, new UpdateRuleCommand()));
        Assert.Throws<ArgumentNullException>(() => RuleRules.Apply(rule, body: null!));
    }

    [Fact]
    public void Filter_NarrowsTheCenters()
    {
        var cost = new AnalyticalCenter { Code = "A", CenterType = "COST_CENTER", Category = "PRODUCTION", IsActive = true };
        var profit = new AnalyticalCenter { Code = "B", CenterType = "PROFIT_CENTER", Category = "PROFIT", IsActive = false };
        var all = new[] { cost, profit }.AsQueryable();

        Assert.Equal(2, new CenterFilter().Apply(all).Count());
        Assert.Equal(["B"], new CenterFilter(CenterType: "PROFIT_CENTER").Apply(all).Select(c => c.Code));
        Assert.Equal(["A"], new CenterFilter(Category: "PRODUCTION").Apply(all).Select(c => c.Code));
        Assert.Equal(["A"], new CenterFilter(IsActive: "true").Apply(all).Select(c => c.Code));
        Assert.Equal(["B"], new CenterFilter(IsActive: "false").Apply(all).Select(c => c.Code));
        Assert.Throws<ArgumentNullException>(() => new CenterFilter().Apply(null!));
    }

    private static bool Is(string actual, string expected) => string.Equals(actual, expected, StringComparison.Ordinal);

    private static Optional<string?> Some(string? value) => new(value);

    private static CenterLookups Lookups(bool exists, bool taken)
    {
        var centers = new Mock<IRepository<AnalyticalCenter>>();
        centers.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<AnalyticalCenter, bool>>>(), It.IsAny<CancellationToken>()))
            .Returns((Expression<Func<AnalyticalCenter, bool>> predicate, CancellationToken _) =>
            {
                var probe = new AnalyticalCenter { Code = "A" };
                var matchesCode = predicate.Compile()(probe);
                return Task.FromResult(matchesCode ? taken : exists);
            });
        return new CenterLookups(centers.Object, new StubProjectLookup());
    }

    private static UpdateCenterCommand FullForm() => new()
    {
        ParentId = new Optional<Guid?>(Guid.CreateVersion7()),
        Code = Some("C1"),
        Name = Some("Name"),
        NameTranslations = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["it"] = "Nome" }),
        CenterType = Some("PROFIT_CENTER"),
        Category = Some("PROFIT"),
        ManagerUserId = new Optional<Guid?>(Guid.CreateVersion7()),
        ManagerName = Some("Boss"),
        IsActive = new Optional<bool?>(false),
        ValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
        ValidTo = new Optional<DateOnly?>(new DateOnly(2027, 12, 31)),
        DefaultProfitCenterId = new Optional<Guid?>(Guid.CreateVersion7()),
        DefaultProjectId = new Optional<Guid?>(Guid.CreateVersion7()),
        DefaultProductLineId = new Optional<Guid?>(Guid.CreateVersion7()),
        DefaultCostElementType = Some("REVENUE"),
        Metadata = new Optional<JsonElement?>(JsonElement.Parse("""{"a":1}""")),
    };
}
