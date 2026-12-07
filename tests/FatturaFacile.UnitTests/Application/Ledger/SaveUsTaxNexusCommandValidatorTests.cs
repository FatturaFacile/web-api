// <copyright file="SaveUsTaxNexusCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUsTaxNexusCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsACompleteCreation()
    {
        var result = await Validator().ValidateAsync(Valid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheFieldsOfACreation()
    {
        var result = await Validator().ValidateAsync(new SaveUsTaxNexusCommand());

        Assert.Equal(["established_on", "nexus_type", "state"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsABadStateAndAnUnknownType()
    {
        var result = await Validator().ValidateAsync(Valid() with { State = Some<string?>("T1"), NexusType = Some<string?>("virtual") });

        Assert.Equal(["nexus_type", "state"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsAnEndBeforeTheStartOnCreation()
    {
        var before = await Validator().ValidateAsync(Valid() with { EndedOn = Some<DateOnly?>(new DateOnly(2025, 12, 31)) });
        var same = await Validator().ValidateAsync(Valid() with { EndedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)) });

        Assert.Equal(["ended_on"], Names(before));
        Assert.True(same.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsALongRegistrationNumberAndNegativeThresholds()
    {
        var result = await Validator().ValidateAsync(Valid() with
        {
            RegistrationNumber = Some<string?>(new string('r', 61)),
            SalesThreshold = Some<decimal?>(-1m),
            TransactionsThreshold = Some<int?>(-1),
        });

        Assert.Equal(["registration_number", "sales_threshold", "transactions_threshold"], Names(result));
    }

    [Fact]
    public async Task Validate_AcceptsZeroThresholdsAndTheLongestRegistrationNumber()
    {
        var result = await Validator().ValidateAsync(Valid() with
        {
            RegistrationNumber = Some<string?>(new string('r', 60)),
            SalesThreshold = Some<decimal?>(0m),
            TransactionsThreshold = Some<int?>(0),
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsAnUpdateWithoutFieldsAndDoesNotCompareThePeriods()
    {
        var empty = await Validator().ValidateAsync(new SaveUsTaxNexusCommand(Guid.NewGuid()));
        var periods = await Validator().ValidateAsync(new SaveUsTaxNexusCommand(Guid.NewGuid()) { EstablishedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)), EndedOn = Some<DateOnly?>(new DateOnly(2025, 1, 1)), State = Some<string?>("x") });

        Assert.True(empty.IsValid);
        Assert.True(periods.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateRejectsNullAndUnknownValues()
    {
        var result = await Validator().ValidateAsync(new SaveUsTaxNexusCommand(Guid.NewGuid()) { NexusType = Some<string?>(null), EstablishedOn = Some<DateOnly?>(null) });
        var unknown = await Validator().ValidateAsync(new SaveUsTaxNexusCommand(Guid.NewGuid()) { NexusType = Some<string?>("virtual") });

        Assert.Equal(["established_on", "nexus_type"], Names(result));
        Assert.Equal(["nexus_type"], Names(unknown));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveUsTaxNexusCommand Valid() => new()
    {
        State = Some<string?>("CA"),
        NexusType = Some<string?>("physical"),
        EstablishedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)),
    };

    private static IEnumerable<string> Names(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

    private static SaveUsTaxNexusCommandValidator Validator() => new();
}
