// <copyright file="ItalianTaxWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A tenant with its owner, a read-only user, a user denied both modules and a supplier with a year of activity.
/// </summary>
/// <param name="Tenant">The tenant.</param>
/// <param name="Contact">The contact used as supplier and principal.</param>
/// <param name="ReaderEmail">The read-only user.</param>
/// <param name="DeniedEmail">The denied user.</param>
/// <param name="Client">The client of the owner.</param>
public sealed record ItalianTaxWorld(Guid Tenant, Guid Contact, string ReaderEmail, string DeniedEmail, HttpClient Client) : IDisposable
{
    /// <inheritdoc />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "IDISP007:Don't dispose injected", Justification = "The world owns the client it was created with.")]
    public void Dispose() => Client.Dispose();
}
