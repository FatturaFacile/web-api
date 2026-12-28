// <copyright file="IAssociationCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>The entries of one catalog.</summary>
public interface IAssociationCatalog
{
    /// <summary>Lists the entries with the grid protocol.</summary>
    /// <param name="grid">The grid request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of entries.</returns>
    public Task<GridResult<IReadOnlyDictionary<string, object?>>> ListAsync(GridRequest grid, CancellationToken cancellationToken);

    /// <summary>Reads an entry.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<IReadOnlyDictionary<string, object?>> GetAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Creates an entry.</summary>
    /// <param name="payload">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<IReadOnlyDictionary<string, object?>> CreateAsync(JsonElement payload, CancellationToken cancellationToken);

    /// <summary>Updates the fields present in the payload.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="payload">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<IReadOnlyDictionary<string, object?>> UpdateAsync(Guid id, JsonElement payload, CancellationToken cancellationToken);

    /// <summary>Deletes an entry.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
