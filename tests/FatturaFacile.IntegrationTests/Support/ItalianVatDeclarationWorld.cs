// <copyright file="ItalianVatDeclarationWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A tenant with an Italian VAT number, the Erario c/IVA account and a fiscal period to book on.
/// </summary>
/// <param name="Vat">The Italian VAT world.</param>
/// <param name="Erario">The Erario c/IVA account.</param>
/// <param name="Other">The contra account.</param>
/// <param name="Period">The fiscal period of the journals.</param>
public sealed record ItalianVatDeclarationWorld(ItalianVatWorld Vat, Guid Erario, Guid Other, Guid Period) : IDisposable
{
    /// <summary>Gets the client of the owner.</summary>
    public HttpClient Client => Vat.Client;

    /// <inheritdoc />
    [SuppressMessage("Reliability", "IDISP007:Don't dispose injected", Justification = "The world owns the world it wraps.")]
    public void Dispose() => Vat.Dispose();
}
