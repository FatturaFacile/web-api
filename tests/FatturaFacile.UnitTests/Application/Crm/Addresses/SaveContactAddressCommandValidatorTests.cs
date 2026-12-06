// <copyright file="SaveContactAddressCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Addresses;
using FatturaFacile.Domain.Crm;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Addresses;

public sealed class SaveContactAddressCommandValidatorTests
{
    private readonly SaveContactAddressCommandValidator _validator = new();

    [Fact]
    public async Task Create_RequiresTypeStreetPostalCodeCityAndCountry()
    {
        var result = await _validator.ValidateAsync(new SaveContactAddressCommand(Guid.NewGuid()));

        Assert.Equal(["city", "country", "postal_code", "street", "type"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The street field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Create_WithValidFields_Passes()
    {
        var result = await _validator.ValidateAsync(Valid(new SaveContactAddressCommand(Guid.NewGuid())));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Update_WithoutFields_Passes()
    {
        var result = await _validator.ValidateAsync(new SaveContactAddressCommand(Guid.NewGuid(), Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Update_PresentNullsOfRequiredFields_Fail()
    {
        var command = new SaveContactAddressCommand(Guid.NewGuid(), Guid.NewGuid())
        {
            Type = Set<string?>(null),
            Street = Set<string?>(null),
            PostalCode = Set<string?>(null),
            City = Set<string?>(null),
            Country = Set<string?>(null),
        };

        var result = await _validator.ValidateAsync(command);

        Assert.Equal(5, result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public async Task Fields_AreCheckedForLengthTypeAndCountry()
    {
        var command = new SaveContactAddressCommand(Guid.NewGuid(), Guid.NewGuid())
        {
            Type = Set<string?>("x"),
            Label = Set<string?>(new string('l', ContactAddress.LabelMaxLength + 1)),
            RecipientName = Set<string?>(new string('r', ContactAddress.TextMaxLength + 1)),
            Street = Set<string?>(new string('s', ContactAddress.TextMaxLength + 1)),
            HouseNumber = Set<string?>(new string('h', ContactAddress.CodeMaxLength + 1)),
            PostalCode = Set<string?>(new string('p', ContactAddress.CodeMaxLength + 1)),
            City = Set<string?>(new string('c', ContactAddress.TextMaxLength + 1)),
            StateCanton = Set<string?>(new string('t', ContactAddress.StateMaxLength + 1)),
            Country = Set<string?>("CHE"),
        };

        var result = await _validator.ValidateAsync(command);

        var names = result.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var field in new[] { "type", "label", "recipient_name", "street", "house_number", "postal_code", "city", "state_canton", "country" })
        {
            Assert.Contains(field, names);
        }

        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected type is invalid.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The country field must be 2 characters.", StringComparison.Ordinal));
    }

    private static SaveContactAddressCommand Valid(SaveContactAddressCommand command) => command with
    {
        Type = Set<string?>(ContactAddressTypes.Billing),
        Street = Set<string?>("Main St"),
        PostalCode = Set<string?>("8000"),
        City = Set<string?>("Zurich"),
        Country = Set<string?>("ch"),
    };
}
