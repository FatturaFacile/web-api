// <copyright file="UsTaxRuleExtensionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UsTaxRuleExtensionsTests
{
    private readonly Probe _validator = new();

    [Theory]
    [InlineData("CA", true)]
    [InlineData("ca", true)]
    [InlineData("C", false)]
    [InlineData("CAL", false)]
    [InlineData("C1", false)]
    [InlineData(null, false)]
    public void StateCode_RequiresTwoLetters(string? state, bool valid)
    {
        var result = _validator.Validate(new Subject(state, null));

        Assert.Equal(valid, !result.Errors.Exists(e => string.Equals(e.PropertyName, nameof(Subject.State), StringComparison.Ordinal)));
    }

    [Fact]
    public void StateCode_ExplainsTheRule()
    {
        var result = _validator.Validate(new Subject("C", null));

        Assert.Equal("The state field must be 2 letters.", Assert.Single(result.Errors, e => string.Equals(e.PropertyName, nameof(Subject.State), StringComparison.Ordinal)).ErrorMessage);
    }

    [Fact]
    public void AtMost_LimitsTheLength()
    {
        Assert.True(_validator.Validate(new Subject("CA", "abc")).IsValid);
        Assert.True(_validator.Validate(new Subject("CA", null)).IsValid);

        var result = _validator.Validate(new Subject("CA", "abcd"));

        Assert.Equal("The name field must not be greater than 3 characters.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public void Extensions_RejectAMissingRuleBuilder()
    {
        _ = Assert.Throws<ArgumentNullException>(() => UsTaxRuleExtensions.StateCode<Subject>(null!));
        _ = Assert.Throws<ArgumentNullException>(() => UsTaxRuleExtensions.AtMost<Subject>(null!, 3, "name"));
    }

    private sealed record Subject(string? State, string? Name);

    private sealed class Probe : AbstractValidator<Subject>
    {
        public Probe()
        {
            _ = RuleFor(s => s.State).StateCode();
            _ = RuleFor(s => s.Name).AtMost(3, "name");
        }
    }
}
