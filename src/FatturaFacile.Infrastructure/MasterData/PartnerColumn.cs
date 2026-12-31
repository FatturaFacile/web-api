// <copyright file="PartnerColumn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterData;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FatturaFacile.Infrastructure.MasterData;

/// <summary>A column of some table that holds a partner or supplier identifier.</summary>
/// <param name="entity">The entity.</param>
/// <param name="property">The property.</param>
public abstract class PartnerColumn(IEntityType entity, IProperty property)
{
    /// <summary>Gets the entity.</summary>
    public IEntityType Entity { get; } = entity;

    /// <summary>Gets the property.</summary>
    public IProperty Property { get; } = property;

    /// <summary>Gets the table.</summary>
    public string Table => Entity.GetTableName()!;

    /// <summary>Gets the column.</summary>
    public string Column => Property.GetColumnName();

    /// <summary>Counts the rows of the tenant per identifier.</summary>
    /// <param name="context">The database.</param>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    public abstract Task<IReadOnlyDictionary<Guid, int>> CountAsync(ApplicationDbContext context, IReadOnlyList<Guid> ids, CancellationToken cancellationToken);

    /// <summary>Moves the rows of one identifier to another on the tracked entities.</summary>
    /// <param name="context">The database.</param>
    /// <param name="from">The identifier to replace.</param>
    /// <param name="to">The new identifier.</param>
    /// <param name="request">The merge.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows moved and retained.</returns>
    public abstract Task<(int Moved, int Retained)> MoveAsync(ApplicationDbContext context, Guid from, Guid to, PartnerRepointRequest request, CancellationToken cancellationToken);
}
