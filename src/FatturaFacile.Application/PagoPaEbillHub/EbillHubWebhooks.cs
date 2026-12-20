// <copyright file="EbillHubWebhooks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>The addresses of the webhooks of the eBill hub.</summary>
public static class EbillHubWebhooks
{
    /// <summary>Gets the path of the webhook of a biller profile.</summary>
    /// <param name="slug">The secret part of the address.</param>
    /// <returns>The path.</returns>
    public static string PathOf(string slug) => "/api/v1/webhooks/ebill-hub/" + slug;
}
