// <copyright file="IBulkReferenceInspector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Finds which records other rows point at.</summary>
public interface IBulkReferenceInspector
{
    /// <summary>Returns the ids referenced by a row of any table.</summary>
    /// <param name="target">The entity type of the records.</param>
    /// <param name="propertySuffixes">The endings of the property names that hold such ids.</param>
    /// <param name="ids">The records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The referenced ids.</returns>
    public Task<IReadOnlyCollection<Guid>> FindReferencedAsync(
        Type target,
        IReadOnlyList<string> propertySuffixes,
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken);

    /// <summary>Counts the references to records of the tenant, in every company.</summary>
    /// <param name="target">The referenced type.</param>
    /// <param name="propertySuffixes">The endings of the referencing property names.</param>
    /// <param name="ids">The referenced records.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of references.</returns>
    public Task<int> CountReferencesAsync(
        Type target,
        IReadOnlyList<string> propertySuffixes,
        IReadOnlyCollection<Guid> ids,
        Guid tenantId,
        CancellationToken cancellationToken);

    /// <summary>Moves the references of the tenant from some records to another one, at once.</summary>
    /// <param name="target">The referenced type.</param>
    /// <param name="propertySuffixes">The endings of the referencing property names.</param>
    /// <param name="ids">The records left behind.</param>
    /// <param name="replacement">The record taking over.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of references moved.</returns>
    public Task<int> RepointAsync(
        Type target,
        IReadOnlyList<string> propertySuffixes,
        IReadOnlyCollection<Guid> ids,
        Guid replacement,
        Guid tenantId,
        CancellationToken cancellationToken);
}
