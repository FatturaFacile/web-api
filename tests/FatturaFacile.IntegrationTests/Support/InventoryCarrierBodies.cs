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
}
