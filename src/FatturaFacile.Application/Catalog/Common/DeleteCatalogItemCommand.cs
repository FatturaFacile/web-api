// <copyright file="DeleteCatalogItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Application.Catalog.Common;

/// <summary>
/// Deletes one catalog row ("DELETE /api/v1/catalog/.../{id}") for the resources without child rows.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <param name="Id">The row identifier.</param>
public sealed record DeleteCatalogItemCommand<TEntity>(Guid Id) : ICommand<bool>, ITransactionalRequest
    where TEntity : class, IEntity;
