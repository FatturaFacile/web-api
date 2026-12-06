// <copyright file="DropshipRecipientResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipRecipientResolverTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Resolve_TrimsTheGivenPartsAndUppercasesTheCountry()
    {
        var map = DropshipRecipientResolver.Resolve(Full(), null);

        Assert.Equal(("Final Customer", "Via Roma", "CH", "1", "TI", "+41 91", "a@b.ch", "Back door"), (map["name"], map["street"], map["country_code"], map["house_number"], map["region"], map["phone"], map["email"], map["delivery_notes"]));
    }

    [Fact]
    public void Resolve_LeavesOutTheOptionalPartsThatWereNotGiven()
    {
        var map = DropshipRecipientResolver.Resolve(new DropshipAddressInput { Name = "N", Street = "S", PostalCode = "1", City = "C", CountryCode = "CH", Phone = " " }, null);

        Assert.Equal(["city", "country_code", "name", "postal_code", "street"], map.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Resolve_TheNameDefaultsToTheCustomer()
    {
        var customer = _harness.AddCustomer("IT", "Customer SA");

        var map = DropshipRecipientResolver.Resolve(Full() with { Name = " " }, customer);

        Assert.Equal("Customer SA", map["name"]);
    }

    [Theory]
    [InlineData("name")]
    [InlineData("street")]
    [InlineData("postal_code")]
    [InlineData("city")]
    [InlineData("country_code")]
    public void Resolve_RefusesAMissingMandatoryPart(string missing)
    {
        var address = missing switch
        {
            "name" => Full() with { Name = null },
            "street" => Full() with { Street = null },
            "postal_code" => Full() with { PostalCode = " " },
            "city" => Full() with { City = null },
            _ => Full() with { CountryCode = string.Empty },
        };

        var error = Assert.Throws<RequestValidationException>(() => DropshipRecipientResolver.Resolve(address, null));

        Assert.Equal(["delivery_address." + missing], error.Errors.Keys);
    }

    [Fact]
    public void Resolve_RefusesAMissingAddress() =>
        Assert.Throws<ArgumentNullException>(() => DropshipRecipientResolver.Resolve(null!, null));

    private static DropshipAddressInput Full() => new()
    {
        Name = " Final Customer ",
        Street = " Via Roma ",
        HouseNumber = "1",
        PostalCode = "6900",
        City = "Lugano",
        Region = "TI",
        CountryCode = " ch ",
        Phone = "+41 91",
        Email = "a@b.ch",
        DeliveryNotes = "Back door",
    };
}
