// <copyright file="CarrierSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Inventory.Book;
using FatturaFacile.Application.Inventory.Carriers;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class CarrierSettingsTests
{
    [Fact]
    public void Drivers_AreDescribed_AndLocalHasNoCredentials()
    {
        Assert.Contains("dhl", CarrierDrivers.Names);
        Assert.Equal(CarrierDrivers.Definitions.Count, CarrierDrivers.Names.Count);
        Assert.Null(CarrierDrivers.Find("pigeon"));
        Assert.Null(CarrierDrivers.Find(null));
        Assert.True(CarrierDrivers.Find("dhl")!.Capabilities.Rates);
        Assert.False(CarrierDrivers.Find(CarrierDrivers.Local)!.Capabilities.Rates);
        Assert.Contains("api_key", CarrierDrivers.CredentialKeys("dhl")!);
        Assert.True(CarrierDrivers.CredentialKeys(CarrierDrivers.Local) is null or { Count: 0 });
        Assert.Null(CarrierDrivers.CredentialKeys("pigeon"));
    }

    [Fact]
    public void Merge_KeepsStoredValuesWhereTheNewOnesAreEmpty()
    {
        var stored = JsonNode.Parse("""{"api_key":"old","api_secret":"s","sender":{"name":"A","city":"B"}}""")!.AsObject();
        var incoming = JsonNode.Parse("""{"api_key":"new","api_secret":"","sender":{"city":"C"},"extra":null}""")!.AsObject();

        var merged = CarrierCredentialVault.Merge(stored, incoming);

        Assert.Equal("new", CarrierCredentialVault.Text(merged, "api_key"));
        Assert.Equal("s", CarrierCredentialVault.Text(merged, "api_secret"));
        Assert.Equal("A", merged["sender"]!["name"]!.GetValue<string>());
        Assert.Equal("C", merged["sender"]!["city"]!.GetValue<string>());
        Assert.Equal(["api_key", "api_secret", "sender"], CarrierCredentialVault.ConfiguredKeys(merged));
        Assert.Null(CarrierCredentialVault.Text(merged, "sender"));
        Assert.Null(CarrierCredentialVault.Text(merged, "missing"));
    }

    [Fact]
    public void From_ReadsAnObject_AndIgnoresAnythingElse()
    {
        using var document = JsonDocument.Parse("""{"a":"1"}""");

        Assert.Equal("1", CarrierCredentialVault.Text(CarrierCredentialVault.From(document.RootElement), "a"));
        Assert.Empty(CarrierCredentialVault.From(null));
    }

    [Fact]
    public void BookSerializer_FormatsNumbers_AndHashesThePayload()
    {
        Assert.Equal("1.5000", InventoryBookSerializer.Four(1.5m));
        Assert.Equal("1.50", InventoryBookSerializer.Two(1.5m));
        Assert.Equal(64, InventoryBookSerializer.Checksum("x").Length);
        Assert.Equal(InventoryBookSerializer.Checksum("x"), InventoryBookSerializer.Checksum("x"));
        Assert.NotEqual(InventoryBookSerializer.Checksum("x"), InventoryBookSerializer.Checksum("y"));
    }
}
