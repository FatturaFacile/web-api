// <copyright file="SaveCreditLimitCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Credit;

public sealed class SaveCreditLimitCommandValidatorTests
{
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly Contact _contact = new(ContactTypes.Customer, "CH");

    public SaveCreditLimitCommandValidatorTests()
    {
        _contacts.Items.Add(_contact);
    }

    [Fact]
    public async Task Create_WithTheRequiredFields_IsValid() =>
        Assert.True((await Validate(Valid())).IsValid);

    [Fact]
    public async Task Create_WithEveryFieldAtItsBound_IsValid()
    {
        var command = Valid() with
        {
            GrantedLimit = Set<decimal?>(CreditWireValues.MaxAmount),
            InsuredLimit = Set<decimal?>(0m),
            InsurerName = Set<string?>(new string('i', 150)),
            PolicyNumber = Set<string?>(new string('p', 100)),
            CoveragePercentage = Set<decimal?>(100m),
            MaxOverdueDays = Set<int?>(3650),
            OverdueToleranceAmount = Set<decimal?>(12.34m),
            ValidTo = Set<DateOnly?>(new DateOnly(2027, 1, 1)),
            IsActive = Set<bool?>(false),
            Notes = Set<string?>(new string('n', 2000)),
        };

        Assert.True((await Validate(command)).IsValid);
    }

    [Fact]
    public async Task Create_WithNullOptionalFields_IsValid()
    {
        var command = Valid() with
        {
            InsuredLimit = Set<decimal?>(null),
            CoveragePercentage = Set<decimal?>(null),
            OverdueToleranceAmount = Set<decimal?>(null),
            IsActive = Set<bool?>(null),
            InsurerName = Set<string?>(null),
            MaxOverdueDays = Set<int?>(null),
        };

        Assert.True((await Validate(command)).IsValid);
    }

    [Fact]
    public async Task Create_WithoutFields_ReportsTheRequiredOnes() =>
        Assert.Equal(
            ["currency", "customer_id", "granted_limit", "reaction_policy", "valid_from"],
            Fields(await Validate(new SaveCreditLimitCommand())));

    [Fact]
    public async Task Create_RefusesAnUnknownCustomer() =>
        Assert.Equal(["customer_id"], Fields(await Validate(Valid() with { CustomerId = Set<Guid?>(Guid.NewGuid()) })));

    [Fact]
    public async Task Update_WithoutFields_IsValid() =>
        Assert.True((await Validate(new SaveCreditLimitCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Update_IgnoresTheCustomer() =>
        Assert.True((await Validate(new SaveCreditLimitCommand(Guid.NewGuid()) { CustomerId = Set<Guid?>(Guid.NewGuid()) })).IsValid);

    [Fact]
    public async Task Update_SendingNullForTheFieldsThatCannotBeNull_ReportsThem()
    {
        var command = new SaveCreditLimitCommand(Guid.NewGuid())
        {
            Currency = Set<string?>(null),
            GrantedLimit = Set<decimal?>(null),
            InsuredLimit = Set<decimal?>(null),
            CoveragePercentage = Set<decimal?>(null),
            OverdueToleranceAmount = Set<decimal?>(null),
            ReactionPolicy = Set<string?>(null),
            ValidFrom = Set<DateOnly?>(null),
            IsActive = Set<bool?>(null),
        };

        Assert.Equal(
            ["coverage_percentage", "currency", "granted_limit", "insured_limit", "is_active", "overdue_tolerance_amount", "reaction_policy", "valid_from"],
            Fields(await Validate(command)));
    }

    [Fact]
    public async Task Update_SendingNullForTheNullableFields_IsValid()
    {
        var command = new SaveCreditLimitCommand(Guid.NewGuid())
        {
            InsurerName = Set<string?>(null),
            PolicyNumber = Set<string?>(null),
            MaxOverdueDays = Set<int?>(null),
            ValidTo = Set<DateOnly?>(null),
            Notes = Set<string?>(null),
        };

        Assert.True((await Validate(command)).IsValid);
    }

    [Fact]
    public async Task Save_ChecksTheAmounts()
    {
        Assert.Equal(["granted_limit"], Fields(await Validate(Valid() with { GrantedLimit = Set<decimal?>(-0.01m) })));
        Assert.Equal(["granted_limit"], Fields(await Validate(Valid() with { GrantedLimit = Set<decimal?>(CreditWireValues.MaxAmount + 1m) })));
        Assert.Equal(["granted_limit"], Fields(await Validate(Valid() with { GrantedLimit = Set<decimal?>(10.001m) })));
        Assert.Equal(["insured_limit"], Fields(await Validate(Valid() with { InsuredLimit = Set<decimal?>(-1m) })));
        Assert.Equal(["overdue_tolerance_amount"], Fields(await Validate(Valid() with { OverdueToleranceAmount = Set<decimal?>(1.234m) })));
    }

    [Fact]
    public async Task Save_ChecksTheCoverageAndTheOverdueDays()
    {
        Assert.Equal(["coverage_percentage"], Fields(await Validate(Valid() with { CoveragePercentage = Set<decimal?>(100.01m) })));
        Assert.Equal(["coverage_percentage"], Fields(await Validate(Valid() with { CoveragePercentage = Set<decimal?>(-1m) })));
        Assert.Equal(["max_overdue_days"], Fields(await Validate(Valid() with { MaxOverdueDays = Set<int?>(-1) })));
        Assert.Equal(["max_overdue_days"], Fields(await Validate(Valid() with { MaxOverdueDays = Set<int?>(3651) })));
    }

    [Fact]
    public async Task Save_ChecksTheCurrencyAndTheReactionPolicy()
    {
        Assert.Equal(["currency"], Fields(await Validate(Valid() with { Currency = Set<string?>("EU") })));
        Assert.Equal(["currency"], Fields(await Validate(Valid() with { Currency = Set<string?>("EURO") })));
        Assert.Equal(["reaction_policy"], Fields(await Validate(Valid() with { ReactionPolicy = Set<string?>("bogus") })));
    }

    [Fact]
    public async Task Save_LimitsTheTexts()
    {
        Assert.Equal(["insurer_name"], Fields(await Validate(Valid() with { InsurerName = Set<string?>(new string('i', 151)) })));
        Assert.Equal(["policy_number"], Fields(await Validate(Valid() with { PolicyNumber = Set<string?>(new string('p', 101)) })));
        Assert.Equal(["notes"], Fields(await Validate(Valid() with { Notes = Set<string?>(new string('n', 2001)) })));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private SaveCreditLimitCommand Valid() => new()
    {
        CustomerId = Set<Guid?>(_contact.Id),
        Currency = Set<string?>("EUR"),
        GrantedLimit = Set<decimal?>(1000m),
        ReactionPolicy = Set<string?>("warning"),
        ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
    };

    private Task<ValidationResult> Validate(SaveCreditLimitCommand command) =>
        new SaveCreditLimitCommandValidator(_contacts).ValidateAsync(command);
}
