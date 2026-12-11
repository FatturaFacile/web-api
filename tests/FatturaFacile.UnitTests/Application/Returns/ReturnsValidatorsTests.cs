// <copyright file="ReturnsValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Returns.Settings;
using FatturaFacile.Application.Returns.Warranties;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class ReturnsValidatorsTests
{
    private static readonly DateOnly Start = new(2026, 1, 1);

    [Fact]
    public void Settings_NeedAWindowBetweenZeroAndTheLimit()
    {
        var validator = new UpdateReturnsSettingsCommandValidator();

        Assert.Equal(["return_window_days"], Keys(validator.Validate(new UpdateReturnsSettingsCommand())));
        Assert.Equal(["return_window_days"], Keys(validator.Validate(new UpdateReturnsSettingsCommand { ReturnWindowDays = Some<int?>(-1) })));
        Assert.Equal(["return_window_days"], Keys(validator.Validate(new UpdateReturnsSettingsCommand { ReturnWindowDays = Some<int?>(3651) })));
        Assert.True(validator.Validate(new UpdateReturnsSettingsCommand { ReturnWindowDays = Some<int?>(0) }).IsValid);
        Assert.True(validator.Validate(new UpdateReturnsSettingsCommand { ReturnWindowDays = Some<int?>(3650) }).IsValid);
    }

    [Fact]
    public void NewReason_NeedsALowercaseCodeAndALabel()
    {
        var validator = new CreateReasonCodeCommandValidator();
        var valid = new CreateReasonCodeCommand { Code = Some<string?>("broken_2"), Label = Some<string?>("Broken") };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["code", "label"], Keys(validator.Validate(new CreateReasonCodeCommand())));
        Assert.Equal(["code"], Keys(validator.Validate(valid with { Code = Some<string?>("Broken-1") })));
        Assert.Equal(["code"], Keys(validator.Validate(valid with { Code = Some<string?>(new string('a', 41)) })));
        Assert.Equal(["label"], Keys(validator.Validate(valid with { Label = Some<string?>(new string('a', 121)) })));
    }

    [Fact]
    public void ReasonChange_NeedsALabelOnlyWhenItIsSent()
    {
        var validator = new UpdateReasonCodeCommandValidator();

        Assert.True(validator.Validate(new UpdateReasonCodeCommand()).IsValid);
        Assert.Equal(["label"], Keys(validator.Validate(new UpdateReasonCodeCommand { Label = Some<string?>(null) })));
        Assert.Equal(["label"], Keys(validator.Validate(new UpdateReasonCodeCommand { Label = Some<string?>(new string('a', 121)) })));
        Assert.True(validator.Validate(new UpdateReasonCodeCommand { Label = Some<string?>("New"), IsDefect = Some<bool?>(true), IsActive = Some<bool?>(false) }).IsValid);
    }

    [Fact]
    public void NewWarranty_NeedsTheProductTheCustomerTheUnitAndThePeriod()
    {
        var validator = new CreateWarrantyCommandValidator();
        var valid = new CreateWarrantyCommand
        {
            ProductId = Some<Guid?>(Guid.NewGuid()),
            ContactId = Some<Guid?>(Guid.NewGuid()),
            SerialNumber = Some<string?>("SN-1"),
            StartsOn = Some<DateOnly?>(Start),
            EndsOn = Some<DateOnly?>(Start.AddYears(1)),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { SerialNumber = default, LotNumber = Some<string?>("LOT-1"), CoverageType = Some<string?>("parts"), CoverageTerms = Some<string?>("Parts only") }).IsValid);
        Assert.Equal(["contact_id", "ends_on", "lot_number", "product_id", "serial_number", "starts_on"], Keys(validator.Validate(new CreateWarrantyCommand())));
        Assert.Equal(["lot_number", "serial_number"], Keys(validator.Validate(valid with { SerialNumber = Some<string?>(null) })));
        Assert.Equal(["ends_on"], Keys(validator.Validate(valid with { EndsOn = Some<DateOnly?>(Start.AddDays(-1)) })));
        Assert.Equal(["coverage_type"], Keys(validator.Validate(valid with { CoverageType = Some<string?>("everything") })));
        Assert.Equal(["coverage_terms", "serial_number"], Keys(validator.Validate(valid with { CoverageTerms = Some<string?>(new string('a', 2001)), SerialNumber = Some<string?>(new string('a', 101)) })));
    }

    [Fact]
    public void WarrantyChange_NeedsADateOnlyWhenItIsSent()
    {
        var validator = new UpdateWarrantyCommandValidator();

        Assert.True(validator.Validate(new UpdateWarrantyCommand()).IsValid);
        Assert.Equal(["ends_on", "starts_on"], Keys(validator.Validate(new UpdateWarrantyCommand { StartsOn = Some<DateOnly?>(null), EndsOn = Some<DateOnly?>(null) })));
        Assert.Equal(["coverage_type"], Keys(validator.Validate(new UpdateWarrantyCommand { CoverageType = Some<string?>("nothing") })));
    }

    [Fact]
    public void Void_NeedsAReason()
    {
        var validator = new VoidWarrantyCommandValidator();

        Assert.Equal(["reason"], Keys(validator.Validate(new VoidWarrantyCommand())));
        Assert.Equal(["reason"], Keys(validator.Validate(new VoidWarrantyCommand { Reason = Some<string?>(new string('a', 2001)) })));
        Assert.True(validator.Validate(new VoidWarrantyCommand { Reason = Some<string?>("Mistake") }).IsValid);
    }

    [Fact]
    public void Validity_ChecksTheFormatOfTheDate()
    {
        var validator = new CheckWarrantyValidityQueryValidator();

        Assert.True(validator.Validate(new CheckWarrantyValidityQuery(Guid.NewGuid(), null)).IsValid);
        Assert.True(validator.Validate(new CheckWarrantyValidityQuery(Guid.NewGuid(), "2026-02-03")).IsValid);
        Assert.Equal(["On"], Keys(validator.Validate(new CheckWarrantyValidityQuery(Guid.NewGuid(), "03/02/2026"))));
    }

    [Fact]
    public void WarrantyList_ChecksItsFilters()
    {
        var validator = new ListWarrantiesQueryValidator();
        var grid = new GridRequest();

        Assert.True(validator.Validate(new ListWarrantiesQuery(grid, null, null, null, null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListWarrantiesQuery(grid, "active", Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), "SN", "30", "true")).IsValid);
        Assert.Equal(["ContactId", "Expired", "Expiring", "ProductId", "Search", "Status"], Keys(validator.Validate(new ListWarrantiesQuery(grid, "gone", "x", "y", new string('a', 101), "0", "maybe"))));
        Assert.Equal(["Expiring"], Keys(validator.Validate(new ListWarrantiesQuery(grid, null, null, null, null, "3651", null))));
        Assert.Equal(["Expiring"], Keys(validator.Validate(new ListWarrantiesQuery(grid, null, null, null, null, "abc", null))));
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("TRUE", true)]
    [InlineData(" on ", true)]
    [InlineData("yes", true)]
    [InlineData("0", false)]
    [InlineData("false", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsTruthy_ReadsTheFlagLikeLaravel(string? value, bool expected) =>
        Assert.Equal(expected, ListWarrantiesQueryValidator.IsTruthy(value));

    private static Optional<T> Some<T>(T value) => new(value);

    private static string[] Keys(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
