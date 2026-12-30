// <copyright file="DropshipValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipValidationTests
{
    [Theory]
    [InlineData(null, 0)]
    [InlineData(0.0001, 0)]
    [InlineData(0.0, 1)]
    [InlineData(-1.0, 1)]
    public void GreaterThanZero_FailsForZeroAndNegativeNumbers(double? value, int failures) =>
        Assert.Equal(failures, Run(context => DropshipValidation.GreaterThanZero((decimal?)value, "exchange_rate", context)).Length);

    [Fact]
    public void GreaterThanZero_NamesTheFieldInTheMessage() =>
        Assert.Equal(["The lines 0 uom conversion factor field must be greater than 0."], Run(context => DropshipValidation.GreaterThanZero(0m, "lines.0.uom_conversion_factor", context)));

    [Theory]
    [InlineData(null, 0)]
    [InlineData(1, 0)]
    [InlineData(2, 0)]
    [InlineData(0, 1)]
    public void AtLeast_FailsBelowTheMinimum(int? value, int failures) =>
        Assert.Equal(failures, Run(context => DropshipValidation.AtLeast(value, 1m, "packages", context)).Length);

    [Fact]
    public void AtLeast_ExplainsTheMinimum() =>
        Assert.Equal(["The gross weight field must be at least 0."], Run(context => DropshipValidation.AtLeast(-1m, 0m, "gross_weight", context)));

    [Theory]
    [InlineData(null, 0)]
    [InlineData("CH", 0)]
    [InlineData(" CH ", 0)]
    [InlineData("C", 1)]
    [InlineData("CHE", 1)]
    public void ExactLength_ChecksTheTrimmedText(string? value, int failures) =>
        Assert.Equal(failures, Run(context => DropshipValidation.ExactLength(value, 2, "country_code", context)).Length);

    [Theory]
    [InlineData(null, 0)]
    [InlineData(" ", 0)]
    [InlineData("a@b.ch", 0)]
    [InlineData("nope", 1)]
    public void Email_ChecksTheFormat(string? value, int failures) =>
        Assert.Equal(failures, Run(context => DropshipValidation.Email(value, "delivery_address.email", context)).Length);

    [Theory]
    [InlineData(0, 0)]
    [InlineData(100, 0)]
    [InlineData(50.5, 0)]
    [InlineData(-0.01, 1)]
    [InlineData(100.01, 1)]
    public void Percent_MustBeBetweenZeroAndOneHundred(double value, int failures) =>
        Assert.Equal(failures, Run(context => DropshipValidation.Percent(Math.Round((decimal)value, 8, MidpointRounding.ToEven), "lines.0.discount_cascade.0", context)).Length);

    [Fact]
    public void Percent_ExplainsBothBounds()
    {
        Assert.Equal(["The discount field must be at least 0."], Run(context => DropshipValidation.Percent(-1m, "discount", context)));
        Assert.Equal(["The discount field must not be greater than 100."], Run(context => DropshipValidation.Percent(101m, "discount", context)));
    }

    [Fact]
    public void Helpers_RefuseAMissingContext()
    {
        Assert.Throws<ArgumentNullException>(() => DropshipValidation.GreaterThanZero<object>(1m, "f", null!));
        Assert.Throws<ArgumentNullException>(() => DropshipValidation.AtLeast<object>(1m, 0m, "f", null!));
        Assert.Throws<ArgumentNullException>(() => DropshipValidation.ExactLength<object>("x", 1, "f", null!));
        Assert.Throws<ArgumentNullException>(() => DropshipValidation.Email<object>("a@b.ch", "f", null!));
        Assert.Throws<ArgumentNullException>(() => DropshipValidation.Percent<object>(1m, "f", null!));
    }

    [Fact]
    public void Helpers_RefuseAMissingFieldName()
    {
        var validator = new InlineValidator<object>();
        _ = validator.RuleFor(x => x).Custom((_, context) =>
        {
            Assert.Throws<ArgumentNullException>(() => DropshipValidation.GreaterThanZero(1m, null!, context));
            Assert.Throws<ArgumentNullException>(() => DropshipValidation.AtLeast(1m, 0m, null!, context));
            Assert.Throws<ArgumentNullException>(() => DropshipValidation.ExactLength("x", 1, null!, context));
            Assert.Throws<ArgumentNullException>(() => DropshipValidation.Email("a@b.ch", null!, context));
            Assert.Throws<ArgumentNullException>(() => DropshipValidation.Percent(1m, null!, context));
        });

        Assert.True(validator.Validate(new object()).IsValid);
    }

    private static string[] Run(Action<ValidationContext<object>> check)
    {
        var validator = new InlineValidator<object>();
        _ = validator.RuleFor(x => x).Custom((_, context) => check(context));
        return [.. validator.Validate(new object()).Errors.Select(f => f.ErrorMessage)];
    }
}
