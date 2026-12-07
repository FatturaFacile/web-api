// <copyright file="ReceivablesAnalyticsWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The customers and invoices the receivables analytics tests read: Acme has an invoice 45 days past due and one not yet due,
/// Beta has one 100 days past due; every invoice is 122 gross.
/// </summary>
/// <param name="Client">The client of the owner of the tenant.</param>
/// <param name="World">The world.</param>
/// <param name="Acme">The first customer.</param>
/// <param name="Beta">The second customer.</param>
public sealed record ReceivablesAnalyticsWorld(HttpClient Client, CatalogWorld World, Guid Acme, Guid Beta) : IDisposable
{
    /// <summary>
    /// Seeds the world.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">The label of the world.</param>
    /// <returns>The world.</returns>
    public static Task<ReceivablesAnalyticsWorld> SeedAsync(ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory, label);
    }

    /// <inheritdoc/>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP007:Don't dispose injected", Justification = "The world owns the client it is built with.")]
    public void Dispose() => Client.Dispose();

    private static async Task<ReceivablesAnalyticsWorld> SeedCoreAsync(ApiFactory factory, string label)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        var acme = await factory.AddContactAsync(world.Tenant, "Acme", configure: c => c.SetFiscalIdentifiers("CHE123456789", null, null, null));
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        await factory.SeedExchangeRateAsync(world.Tenant, "CHF", "EUR", new DateOnly(2020, 1, 1), 1m);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateDatedInvoiceAsync(acme, -60, -45);
        _ = await client.CreateDatedInvoiceAsync(acme, -20, 10);
        _ = await client.CreateDatedInvoiceAsync(beta, -120, -100);
        return new ReceivablesAnalyticsWorld(client, world, acme, beta);
    }
}
