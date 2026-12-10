// <copyright file="ScriptedShop.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The state of a pretend shop shared by the tests of one host: what it answers and what it was asked.
/// </summary>
public sealed class ScriptedShop
{
    /// <summary>The signature accepted by the scripted driver, in the "X-Test-Signature" header.</summary>
    public const string ValidSignature = "valid";

    /// <summary>Gets or sets a value indicating whether the shop accepts the connection.</summary>
    public bool Connected { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the shop fails every call.</summary>
    public bool Failing { get; set; }

    /// <summary>Gets the orders the shop returns, when pulled and when a webhook is delivered.</summary>
    public IList<RemoteOrder> Orders { get; } = [];

    /// <summary>
    /// Builds an order of the shop.
    /// </summary>
    /// <param name="remoteId">The identifier in the shop.</param>
    /// <param name="email">The e-mail of the customer.</param>
    /// <param name="status">The canonical status.</param>
    /// <returns>The order.</returns>
    public static RemoteOrder Order(string remoteId, string email = "buyer@shop.test", string status = "processing") =>
        new(
            remoteId,
            "#" + remoteId,
            status,
            status,
            "EUR",
            new DateOnly(2026, 3, 1),
            new RemoteCustomer("c-" + email, email, "Ada", "Buyer", string.Empty, "+39 02 1234567", new RemoteAddress("Via Roma 1", "20100", "Milano", "MI", "IT")),
            [new RemoteOrderLine(RemoteProductId: "p-1", RemoteVariantId: null, Sku: null, Name: "Widget", Quantity: 2m, UnitPrice: 50m, TaxRate: 22m)]);
}
