// <copyright file="CamtEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// One entry of a camt.053 statement built by the payment import tests.
/// </summary>
/// <param name="Indicator">"CRDT" for a credit, "DBIT" for a debit.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency of the amount.</param>
/// <param name="Remittance">The unstructured remittance information.</param>
/// <param name="Reference">A unique bank reference, so that two entries never share a hash.</param>
public sealed record CamtEntry(string Indicator, decimal Amount, string Currency, string Remittance, string Reference)
{
    /// <summary>
    /// A credit with a fresh bank reference.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="remittance">The remittance information.</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The entry.</returns>
    public static CamtEntry Credit(decimal amount, string remittance, string currency = "EUR") =>
        new("CRDT", amount, currency, remittance, "REF-" + Guid.NewGuid().ToString("N"));

    /// <summary>
    /// A debit with a fresh bank reference.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="remittance">The remittance information.</param>
    /// <returns>The entry.</returns>
    public static CamtEntry Debit(decimal amount, string remittance) =>
        new("DBIT", amount, "EUR", remittance, "REF-" + Guid.NewGuid().ToString("N"));
}
