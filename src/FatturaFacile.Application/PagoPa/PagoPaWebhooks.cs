// <copyright file="PagoPaWebhooks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>The addresses of the webhooks of PagoPA.</summary>
public static class PagoPaWebhooks
{
    /// <summary>Gets the path of the webhook of a configuration.</summary>
    /// <param name="slug">The secret part of the address.</param>
    /// <returns>The path.</returns>
    public static string PathOf(string slug) => "/api/v1/webhooks/pagopa/" + slug;
}
