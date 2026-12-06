// <copyright file="ISbcRecordBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.BoundedContext;

/// <summary>
/// Builds the record a sales bounded context command creates: it applies the defaults and the calculations of the Laravel
/// handler and may change related records (they are saved with the new one).
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
/// <typeparam name="TEntity">The record the command creates.</typeparam>
public interface ISbcRecordBuilder<in TCommand, TEntity>
{
    /// <summary>
    /// Builds the new record from the validated command.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record, not yet stored.</returns>
    public Task<TEntity> BuildAsync(TCommand command, CancellationToken cancellationToken);
}
