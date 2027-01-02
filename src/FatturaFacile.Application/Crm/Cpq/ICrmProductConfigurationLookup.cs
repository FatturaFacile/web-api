// <copyright file="ICrmProductConfigurationLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Reads the saved configurations of the product configurator for the quotes.</summary>
public interface ICrmProductConfigurationLookup
{
    /// <summary>Finds a configuration of the active company that is ready to be quoted.</summary>
    /// <param name="configurationId">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration, or null.</returns>
    public Task<CrmProductConfiguration?> FindQuotableAsync(Guid configurationId, CancellationToken cancellationToken);
}
