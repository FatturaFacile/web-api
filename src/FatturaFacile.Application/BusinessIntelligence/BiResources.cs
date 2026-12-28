// <copyright file="BiResources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The dashboards and saved queries a share points to.</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="queries">The saved queries.</param>
public sealed class BiResources(IRepository<BiDashboard> dashboards, IRepository<BiSavedQuery> queries)
{
    /// <summary>Gets a record of the company.</summary>
    /// <param name="resourceType">The resource type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard or saved query.</returns>
    /// <exception cref="EntityNotFoundException">The company has no such record.</exception>
    public async Task<IBiShareable> GetAsync(string resourceType, Guid id, CancellationToken cancellationToken) =>
        string.Equals(resourceType, BiVocabulary.DashboardResource, StringComparison.Ordinal)
            ? await dashboards.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.DashboardNotFound()
            : await queries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.SavedQueryNotFound();

    /// <summary>Changes who can open a record.</summary>
    /// <param name="resource">The record.</param>
    /// <param name="visibility">The new visibility.</param>
    /// <exception cref="ArgumentOutOfRangeException">The record is neither a dashboard nor a saved query.</exception>
    public void SetVisibility(IBiShareable resource, string visibility)
    {
        ArgumentNullException.ThrowIfNull(resource);
        resource.Visibility = visibility;
        switch (resource)
        {
            case BiDashboard dashboard:
                dashboards.Update(dashboard);
                break;
            case BiSavedQuery query:
                queries.Update(query);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(resource));
        }
    }
}
