// <copyright file="ICustomFieldDefinitionStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields;

/// <summary>
/// Reads the definitions of the current company, the archived (soft deleted) ones included on request, as tracked
/// entities.
/// </summary>
public interface ICustomFieldDefinitionStore
{
    /// <summary>Lists definitions by entity and position.</summary>
    /// <param name="entityType">The entity, or <see langword="null"/> for every entity.</param>
    /// <param name="withArchived">Whether the archived ones are included.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The definitions.</returns>
    public Task<IReadOnlyList<CustomFieldDefinition>> ListAsync(string? entityType, bool withArchived, CancellationToken cancellationToken);

    /// <summary>Finds a definition.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="withArchived">Whether an archived one is found.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The definition, or <see langword="null"/>.</returns>
    public Task<CustomFieldDefinition?> FindAsync(Guid id, bool withArchived, CancellationToken cancellationToken);
}
