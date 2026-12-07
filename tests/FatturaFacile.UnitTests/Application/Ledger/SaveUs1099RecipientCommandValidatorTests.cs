// <copyright file="SaveUs1099RecipientCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUs1099RecipientCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsACreationWithTheNameOnly()
    {
        var result = await Validator().ValidateAsync(Valid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsAFullCreation()
    {
        var result = await Validator().ValidateAsync(Valid() with
        {
            BusinessName = Some<string?>("Acme LLC"),
            TinType = Some<string?>("ssn"),
            Tin = Some<string?>("123-45-6789"),
            AddressLine = Some<string?>("1 Main St"),
            City = Some<string?>("Austin"),
            State = Some<string?>("TX"),
            Zip = Some<string?>("78701"),
            DefaultForm = Some<string?>("1099-MISC"),
            IsExempt = Some<bool?>(false),
            W9ReceivedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)),
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheNameOnCreation()
    {
        var missing = await Validator().ValidateAsync(new SaveUs1099RecipientCommand());
        var blank = await Validator().ValidateAsync(new SaveUs1099RecipientCommand { Name = Some<string?>(" ") });

        Assert.Equal(["name"], Names(missing));
        Assert.Equal(["name"], Names(blank));
    }

    [Fact]
    public async Task Validate_RejectsTextsThatAreTooLong()
    {
        var result = await Validator().ValidateAsync(new SaveUs1099RecipientCommand
        {
            Name = Some<string?>(new string('n', 191)),
            BusinessName = Some<string?>(new string('b', 191)),
            AddressLine = Some<string?>(new string('a', 191)),
            City = Some<string?>(new string('c', 81)),
            Zip = Some<string?>(new string('z', 11)),
        });

        Assert.Equal(["address_line", "business_name", "city", "name", "zip"], Names(result));
    }

    [Fact]
    public async Task Validate_AcceptsTextsOfTheMaximumLength()
    {
        var result = await Validator().ValidateAsync(new SaveUs1099RecipientCommand
        {
            Name = Some<string?>(new string('n', 190)),
            BusinessName = Some<string?>(new string('b', 190)),
            AddressLine = Some<string?>(new string('a', 190)),
            City = Some<string?>(new string('c', 80)),
            Zip = Some<string?>(new string('z', 10)),
        });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("12-345678")]
    [InlineData("1234")]
    [InlineData("ab-3456789")]
    [InlineData("123-456-789")]
    public async Task Validate_RejectsAMalformedTin(string tin)
    {
        var result = await Validator().ValidateAsync(Valid() with { Tin = Some<string?>(tin) });

        Assert.Equal(["tin"], Names(result));
    }

    [Fact]
    public async Task Validate_AcceptsANullTinAndRejectsUnknownTypesFormsAndStates()
    {
        var cleared = await Validator().ValidateAsync(Valid() with { Tin = Some<string?>(null) });
        var bad = await Validator().ValidateAsync(Valid() with { TinType = Some<string?>("itin"), DefaultForm = Some<string?>("1099-K"), State = Some<string?>("T1") });
        var nullTypes = await Validator().ValidateAsync(Valid() with { TinType = Some<string?>(null), DefaultForm = Some<string?>(null) });

        Assert.True(cleared.IsValid);
        Assert.Equal(["default_form", "state", "tin_type"], Names(bad));
        Assert.Equal(["default_form", "tin_type"], Names(nullTypes));
    }

    [Fact]
    public async Task Validate_RejectsANullIsExempt()
    {
        var result = await Validator().ValidateAsync(Valid() with { IsExempt = Some<bool?>(null) });

        Assert.Equal(["is_exempt"], Names(result));
    }

    [Fact]
    public async Task Validate_AnUpdateNeedsNoFieldsButCannotBlankTheName()
    {
        var empty = await Validator().ValidateAsync(new SaveUs1099RecipientCommand(Guid.NewGuid()));
        var blank = await Validator().ValidateAsync(new SaveUs1099RecipientCommand(Guid.NewGuid()) { Name = Some<string?>(string.Empty) });

        Assert.True(empty.IsValid);
        Assert.Equal(["name"], Names(blank));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveUs1099RecipientCommand Valid() => new() { Name = Some<string?>("Acme") };

    private static IEnumerable<string> Names(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

    private static SaveUs1099RecipientCommandValidator Validator() => new();
}
