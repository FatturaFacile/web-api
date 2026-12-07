// <copyright file="SwissVatWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A tenant for the Swiss VAT HTTP tests: an owner (with a signed-in client), a read-only accountant and an accountant whose
/// access to the "swiss_vat" module is denied.
/// </summary>
/// <param name="Tenant">The tenant.</param>
/// <param name="OwnerEmail">The owner.</param>
/// <param name="ReaderEmail">The read-only accountant.</param>
/// <param name="DeniedEmail">The accountant without the module.</param>
/// <param name="Client">The client of the owner.</param>
public sealed record SwissVatWorld(Guid Tenant, string OwnerEmail, string ReaderEmail, string DeniedEmail, HttpClient Client) : IDisposable
{
    /// <inheritdoc/>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "IDISP007:Don't dispose injected", Justification = "The world owns the client it was created with.")]
    public void Dispose() => Client.Dispose();
}
