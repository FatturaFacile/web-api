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
}
