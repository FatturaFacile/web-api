// <copyright file="CatalogOpener.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Opens a catalog for the caller, checking the data protection capability where it applies.</summary>
/// <param name="services">The services of the request.</param>
/// <param name="gate">The capability gate.</param>
public sealed class CatalogOpener(IServiceProvider services, AssociationCapabilityGate gate)
{
    /// <summary>Opens a catalog.</summary>
    /// <param name="name">The catalog name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The catalog.</returns>
    public async Task<IAssociationCatalog> OpenAsync(string name, CancellationToken cancellationToken)
    {
        var definition = AssociationCatalogs.Get(name);
        if (definition.IsPrivacy)
        {
            await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        }

        return definition.Bind(services);
    }
}
