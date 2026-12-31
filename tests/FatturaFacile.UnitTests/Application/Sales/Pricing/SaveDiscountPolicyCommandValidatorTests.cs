// <copyright file="SaveDiscountPolicyCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Pricing;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Pricing;

public sealed class SaveDiscountPolicyCommandValidatorTests
{
    private readonly InMemoryRepository<DiscountPolicy> _policies = new();
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly Mock<IProductLookup> _products = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Guid _tenantId = Guid.NewGuid();

    public SaveDiscountPolicyCommandValidatorTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(_tenantId);
        _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    [Fact]
    public async Task Create_WithTheRequiredFields_IsValid() =>
        Assert.True((await Validate(ValidCreate())).IsValid);

    [Fact]
    public async Task Create_WithoutFields_ReportsTheRequiredOnes()
    {
        var result = await Validate(new SaveDiscountPolicyCommand());

        Assert.Equal(["code", "discount_type", "name", "value"], Fields(result));
    }

    [Fact]
    public async Task Update_WithoutFields_IsValid() =>
        Assert.True((await Validate(new SaveDiscountPolicyCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Code_MustFitAndBeUniquePerTenant()
    {
        var existing = new DiscountPolicy("TAKEN", "Taken");
        existing.AssignTenant(_tenantId);
        _policies.Items.Add(existing);

        Assert.Contains("code", Fields(await Validate(ValidCreate() with { Code = Set<string?>(new string('c', 51)) })));
        Assert.Contains("code", Fields(await Validate(ValidCreate() with { Code = Set<string?>("TAKEN") })));
        Assert.DoesNotContain("code", Fields(await Validate(new SaveDiscountPolicyCommand(existing.Id) { Code = Set<string?>("TAKEN") })));
    }

    [Fact]
    public async Task Name_MustFit() =>
        Assert.Contains("name", Fields(await Validate(ValidCreate() with { Name = Set<string?>(new string('n', 256)) })));

    [Fact]
    public async Task DiscountType_MustBeKnown() =>
        Assert.Contains("discount_type", Fields(await Validate(ValidCreate() with { DiscountType = Set<string?>("bogus") })));

    [Theory]
    [InlineData(-1, true)]
    [InlineData(1_000_000_000, true)]
    [InlineData(1.00001, true)]
    [InlineData(5, false)]
    public async Task Value_MustBeInRangeWithFourDecimals(double value, bool invalid)
    {
        var result = await Validate(ValidCreate() with { Value = Set<decimal?>(Math.Round((decimal)value, 8, MidpointRounding.ToEven)) });

        Assert.Equal(invalid, Fields(result).Contains("value", StringComparer.Ordinal));
    }

    [Fact]
    public async Task Value_CannotBeNull() =>
        Assert.Contains("value", Fields(await Validate(ValidCreate() with { Value = Set<decimal?>(null) })));

    [Theory]
    [InlineData(-1, "min_order_amount")]
    [InlineData(1.005, "min_order_amount")]
    public async Task MinOrderAmount_MustBeNonNegativeWithTwoDecimals(double value, string field) =>
        Assert.Contains(field, Fields(await Validate(ValidCreate() with { MinOrderAmount = Set<decimal?>(Math.Round((decimal)value, 8, MidpointRounding.ToEven)) })));

    [Theory]
    [InlineData(-1)]
    [InlineData(1.00001)]
    public async Task MinQuantity_MustBeNonNegativeWithFourDecimals(double value) =>
        Assert.Contains("min_quantity", Fields(await Validate(ValidCreate() with { MinQuantity = Set<decimal?>(Math.Round((decimal)value, 8, MidpointRounding.ToEven)) })));

    [Fact]
    public async Task ValidTo_MustNotPrecedeValidFrom()
    {
        var from = Set<DateOnly?>(new DateOnly(2026, 2, 1));

        Assert.Contains("valid_to", Fields(await Validate(ValidCreate() with { ValidFrom = from, ValidTo = Set<DateOnly?>(new DateOnly(2026, 1, 1)) })));
        Assert.Contains("valid_to", Fields(await Validate(ValidCreate() with { ValidTo = Set<DateOnly?>(new DateOnly(2026, 1, 1)) })));
        Assert.DoesNotContain("valid_to", Fields(await Validate(ValidCreate() with { ValidFrom = from, ValidTo = Set<DateOnly?>(new DateOnly(2026, 2, 1)) })));
    }

    [Fact]
    public async Task Priority_MustBeInRange() =>
        Assert.Contains("priority", Fields(await Validate(ValidCreate() with { Priority = Set<int?>(-1) })));

    [Fact]
    public async Task ContactId_MustExist()
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        _contacts.Items.Add(contact);

        Assert.Contains("contact_id", Fields(await Validate(ValidCreate() with { ContactId = Set<Guid?>(Guid.NewGuid()) })));
        Assert.DoesNotContain("contact_id", Fields(await Validate(ValidCreate() with { ContactId = Set<Guid?>(contact.Id) })));
    }

    [Fact]
    public async Task Rules_MustNotBeTooMany()
    {
        var rules = Enumerable.Repeat(new DiscountPolicyRuleInput(null, null, null, null, 1m, null), SaveDiscountPolicyCommandValidator.MaxRules + 1).ToList();

        Assert.Contains("rules", Fields(await Validate(ValidCreate() with { Rules = Set<IReadOnlyList<DiscountPolicyRuleInput>?>(rules) })));
    }

    [Fact]
    public async Task Rules_ReportTheUnknownReferencesAndTheValuesOutOfRange()
    {
        _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var bad = new DiscountPolicyRuleInput(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), -1m, 101m, 1.005m);
        var tooPrecise = new DiscountPolicyRuleInput(null, null, null, 1.001m, -1m, -1m);

        var result = await Validate(ValidCreate() with { Rules = Set<IReadOnlyList<DiscountPolicyRuleInput>?>([bad, tooPrecise]) });

        Assert.Equal(
            [
                "rules.0.contact_id",
                "rules.0.customer_group_id",
                "rules.0.discount_fixed_amount",
                "rules.0.discount_percent",
                "rules.0.min_threshold",
                "rules.0.product_id",
                "rules.1.discount_fixed_amount",
                "rules.1.discount_percent",
                "rules.1.min_threshold",
            ],
            Fields(result));
    }

    [Fact]
    public async Task Rules_AcceptKnownReferencesAndValidValues()
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        _contacts.Items.Add(contact);
        var rule = new DiscountPolicyRuleInput(Guid.NewGuid(), null, contact.Id, 1m, 10m, 2m);

        Assert.True((await Validate(ValidCreate() with { Rules = Set<IReadOnlyList<DiscountPolicyRuleInput>?>([rule]) })).IsValid);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static SaveDiscountPolicyCommand ValidCreate() => new()
    {
        Code = Set<string?>("NEW"),
        Name = Set<string?>("New"),
        DiscountType = Set<string?>(DiscountTypes.Percentage),
        Value = Set<decimal?>(5m),
    };

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<ValidationResult> Validate(SaveDiscountPolicyCommand command) =>
        new SaveDiscountPolicyCommandValidator(_policies, _contacts, _products.Object, _tenants.Object).ValidateAsync(command);
}
