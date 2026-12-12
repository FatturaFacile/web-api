// <copyright file="InventoryCarrierBodies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Request bodies of the carrier tests.
/// </summary>
public static class InventoryCarrierBodies
{
    /// <summary>
    /// A recipient of a parcel.
    /// </summary>
    public static readonly object Recipient = new { name = "Mario <Rossi>", address = "Via Verdi 2", city = "Torino", postal_code = "10100", country = "IT", phone = "+39011", email = "m@rossi.test" };

    /// <summary>
    /// A complete DHL carrier.
    /// </summary>
    /// <param name="code">The carrier code.</param>
    /// <returns>The body.</returns>
    public static object Dhl(string code) => new
    {
        code,
        name = "DHL",
        driver = "dhl",
        contract_number = "C-1",
        credentials = new
        {
            api_key = "key",
            api_secret = "secret",
            sender = new { name = "Acme", street = "Via Roma 1", zip_code = "20100", city = "Milano", country_code = "IT", phone = "+390212345", email = "a@acme.test" },
        },
    };

    /// <summary>
    /// A complete UPS carrier (its API can cancel a shipment).
    /// </summary>
    /// <param name="code">The carrier code.</param>
    /// <returns>The body.</returns>
    public static object Ups(string code) => new
    {
        code,
        name = "UPS",
        driver = "ups",
        contract_number = "C-2",
        tracking_url_template = "https://track.test/{tracking_number}",
        credentials = new
        {
            client_id = "id",
            client_secret = "secret",
            sender = new { name = "Acme", street = "Via Roma 1", zip_code = "20100", city = "Milano", country_code = "IT", phone = "+390212345", email = "a@acme.test" },
        },
    };

}
