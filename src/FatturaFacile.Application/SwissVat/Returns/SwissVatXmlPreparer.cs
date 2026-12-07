// <copyright file="SwissVatXmlPreparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Builds the eCH-0217 XML of a stored return and validates it, with the builder, the schema validator and the quadratura
/// validator of the desktop client: the UID comes from the configuration, the company name from the tenant, and the reverse-charge
/// entries that still await a decision are a quadratura warning.
/// </summary>
/// <param name="configProvider">The Swiss VAT configuration provider.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant of the request.</param>
/// <param name="entries">The reverse-charge entry repository.</param>
public sealed class SwissVatXmlPreparer(
    SwissVatConfigProvider configProvider,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IRepository<SwissVatBezugsteuerEntry> entries)
{
    /// <summary>
    /// Builds and validates the XML of a return.
    /// </summary>
    /// <param name="swissReturn">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document and its validation.</returns>
    public Task<SwissVatXmlDocument> PrepareAsync(SwissVatReturn swissReturn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(swissReturn);
        return PrepareCoreAsync(swissReturn, cancellationToken);
    }

    private async Task<SwissVatXmlDocument> PrepareCoreAsync(SwissVatReturn swissReturn, CancellationToken cancellationToken)
    {
        var settings = await configProvider.ValuesAsync(cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var pending = await SwissVatPendingEntries.CountAsync(entries, swissReturn, cancellationToken).ConfigureAwait(false);
        var result = SwissVatReturnJson.ToResult(swissReturn);
        var quadratura = SwissVatQuadraturaValidator.Validate(result, settings.UidMwst, pending);
        var xml = SuisseTaxXmlBuilder.Build(result, settings.UidMwst, tenant?.LegalName ?? tenant?.Name ?? string.Empty, quadratura.Passed);
        return new SwissVatXmlDocument(xml, SuisseTaxXsdValidator.ValidateAll(xml, settings.UidMwst, quadratura), quadratura);
    }
}
