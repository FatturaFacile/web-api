// <copyright file="CatalogDefinition{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>The description of a catalog stored in one table.</summary>
/// <typeparam name="T">The entity.</typeparam>
public sealed class CatalogDefinition<T> : ICatalogDefinition
    where T : BaseEnterpriseEntity, ITenantEntity, new()
{
    /// <inheritdoc/>
    public required string Name { get; init; }

    /// <inheritdoc/>
    public bool IsPrivacy { get; init; }

    /// <summary>Gets the writable fields.</summary>
    public required IReadOnlyList<CatalogField<T>> Fields { get; init; }

    /// <summary>Gets the derivation of values before an entry is saved, given the company and the secret key.</summary>
    public Action<T, Guid, CatalogSupport>? Prepare { get; init; }

    /// <summary>Gets the read-only values added to an entry.</summary>
    public Action<T, IDictionary<string, object?>>? Extend { get; init; }

    /// <inheritdoc/>
    public IAssociationCatalog Bind(IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return new AssociationCatalog<T>(this, services.GetRequiredService<IRepository<T>>(), services.GetRequiredService<CatalogSupport>());
    }
}
