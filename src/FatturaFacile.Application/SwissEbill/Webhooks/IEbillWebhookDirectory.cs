// <copyright file="IEbillWebhookDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Webhooks;

/// <summary>
/// Finds the issuer owning a webhook address across tenants: the gateway calls anonymously, so no tenant is active and
/// the repository, whose tenant filter would hide every row, cannot be used.
/// </summary>
public interface IEbillWebhookDirectory
{
    /// <summary>
    /// Finds the issuer of a slug.
    /// </summary>
    /// <param name="slug">The unguessable webhook slug.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issuer (read only, soft deleted ones excluded), or <see langword="null"/>.</returns>
    public Task<EbillSetting?> FindBySlugAsync(string slug, CancellationToken cancellationToken);
}
