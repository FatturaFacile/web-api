// <copyright file="IntrastatChecksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intrastat;
using FatturaFacile.Application.Messaging;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules the INTRASTAT validators share.</summary>
public sealed class IntrastatChecksTests
{
    /// <summary>Every check refuses a missing context, field, list or format.</summary>
    [Fact]
    public void Checks_RefuseMissingArguments()
    {
        var context = Context();
        var text = new Optional<string?>("x");

        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Text<object>(null!, "f", text, 1));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Text(context, null!, text, 1));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.OneOf<object>(null!, "f", text, ["x"], required: false, creating: false));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.OneOf(context, null!, text, ["x"], required: false, creating: false));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.OneOf(context, "f", text, null!, required: false, creating: false));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Pattern<object>(null!, "f", text, IntrastatPatterns.Cn8));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Pattern(context, null!, text, IntrastatPatterns.Cn8));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Pattern(context, "f", text, null!));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Flag<object>(null!, "f", default));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Flag(context, null!, default));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.RequiredNumber<object>(null!, "f", default, 1, 2, creating: true));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.RequiredNumber(context, null!, default, 1, 2, creating: true));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Number<object>(null!, "f", default, 1, 2));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Number(context, null!, default, 1, 2));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Whole<object>(null!, "f", default, 2));
        Assert.Throws<ArgumentNullException>(() => IntrastatChecks.Whole(context, null!, default, 2));
    }

    /// <summary>An absent value passes every check but the required ones.</summary>
    [Fact]
    public void Checks_PassWhatIsNotSent()
    {
        var failures = Failures(context =>
        {
            IntrastatChecks.Text(context, "f", default, 1);
            IntrastatChecks.OneOf(context, "f", default, ["x"], required: false, creating: false);
            IntrastatChecks.OneOf(context, "f", new Optional<string?>(value: null), ["x"], required: false, creating: true);
            IntrastatChecks.Pattern(context, "f", default, IntrastatPatterns.Cn8);
            IntrastatChecks.Flag(context, "f", default);
            IntrastatChecks.RequiredNumber(context, "f", default, 1, 2, creating: false);
            IntrastatChecks.Number(context, "f", new Optional<int?>(value: null), 1, 2);
            IntrastatChecks.Whole(context, "f", new Optional<decimal?>(value: null), 2);
        });

        Assert.Empty(failures);
    }

    /// <summary>A required value is missing when the row is created or when it is sent as null.</summary>
    [Fact]
    public void Checks_RequireWhatIsRequired()
    {
        var created = Failures(context =>
        {
            IntrastatChecks.OneOf(context, "flow", default, ["sales"], required: true, creating: true);
            IntrastatChecks.RequiredNumber(context, "year", default, 1, 2, creating: true);
        });
        var changed = Failures(context => IntrastatChecks.OneOf(context, "flow", default, ["sales"], required: true, creating: false));
        var nulled = Failures(context =>
        {
            IntrastatChecks.OneOf(context, "flow", new Optional<string?>(value: null), ["sales"], required: true, creating: false);
            IntrastatChecks.RequiredNumber(context, "year", new Optional<int?>(value: null), 1, 2, creating: false);
        });

        Assert.Equal(2, created.Count);
        Assert.Empty(changed);
        Assert.Equal(2, nulled.Count);
    }

    /// <summary>Numbers are checked against their limits and whole numbers against zero, the limit and their fraction.</summary>
    [Fact]
    public void Checks_ApplyTheLimits()
    {
        var failures = Failures(context =>
        {
            IntrastatChecks.Number(context, "low", new Optional<int?>(0), 1, 5);
            IntrastatChecks.Number(context, "high", new Optional<int?>(6), 1, 5);
            IntrastatChecks.Number(context, "fine", new Optional<int?>(3), 1, 5);
            IntrastatChecks.Whole(context, "fraction", new Optional<decimal?>(1.5m), 10);
            IntrastatChecks.Whole(context, "negative", new Optional<decimal?>(-1m), 10);
            IntrastatChecks.Whole(context, "big", new Optional<decimal?>(11m), 10);
            IntrastatChecks.Whole(context, "fine", new Optional<decimal?>(10m), 10);
            IntrastatChecks.Text(context, "long", new Optional<string?>("abc"), 2);
            IntrastatChecks.Text(context, "short", new Optional<string?>("ab"), 2);
        });

        Assert.Equal(new[] { "low", "high", "fraction", "negative", "big", "long" }, failures.Select(f => f.PropertyName).ToArray());
    }

    private static ValidationContext<object> Context() => new(new object());

    private static IReadOnlyList<ValidationFailure> Failures(Action<ValidationContext<object>> check)
    {
        var validator = new InlineValidator<object>();
        _ = validator.RuleFor(o => o).Custom((_, context) => check(context));
        return validator.Validate(new object()).Errors;
    }
}
