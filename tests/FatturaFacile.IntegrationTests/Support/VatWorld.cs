// <copyright file="VatWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A tenant prepared for the VAT tests: its owner client, the accounts the tests post to and the fiscal period of March 2026.
/// </summary>
/// <param name="Client">The client of the owner.</param>
/// <param name="World">The tenant, the foreign tenant and the users.</param>
/// <param name="Cash">The customer account.</param>
/// <param name="Revenue">The revenue account.</param>
/// <param name="OutputVat">The output VAT account.</param>
/// <param name="InputVat">The input VAT account.</param>
/// <param name="Settlement">The VAT settlement account.</param>
/// <param name="Interest">The interest expense account.</param>
/// <param name="Bank">The bank account.</param>
/// <param name="Expense">The purchase expense account.</param>
/// <param name="March">The fiscal period of March 2026.</param>
public sealed record VatWorld(
    HttpClient Client,
    LedgerWorld World,
    string Cash,
    string Revenue,
    string OutputVat,
    string InputVat,
    string Settlement,
    string Interest,
    string Bank,
    string Expense,
    string March) : IDisposable
{
    /// <inheritdoc/>
    [SuppressMessage("Reliability", "IDISP007:Don't dispose injected", Justification = "The world owns the client it was created with.")]
    public void Dispose() => Client.Dispose();
}
