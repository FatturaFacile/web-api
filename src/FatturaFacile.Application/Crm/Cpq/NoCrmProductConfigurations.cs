// <copyright file="NoCrmProductConfigurations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Used while no product configurator is installed: no configuration can be quoted.</summary>
public sealed class NoCrmProductConfigurations : ICrmProductConfigurationLookup
{
    /// <inheritdoc/>
    public Task<CrmProductConfiguration?> FindQuotableAsync(Guid configurationId, CancellationToken cancellationToken) =>
        Task.FromResult<CrmProductConfiguration?>(null);
}
