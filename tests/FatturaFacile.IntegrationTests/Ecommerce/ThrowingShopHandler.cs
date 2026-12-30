// <copyright file="ThrowingShopHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Ecommerce;

/// <summary>An HTTP handler that fails every request with the given exception.</summary>
/// <param name="failure">The failure.</param>
public sealed class ThrowingShopHandler(Exception failure) : HttpMessageHandler
{
    /// <inheritdoc/>
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        Task.FromException<HttpResponseMessage>(failure);
}
