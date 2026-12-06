// <copyright file="GetCatalogItemQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Application.Catalog.Common;

/// <summary>
/// Gets one catalog row by identifier ("GET /api/v1/catalog/.../{id}") for the resources without child rows.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <typeparam name="TDto">The response type.</typeparam>
/// <param name="Id">The row identifier.</param>
public sealed record GetCatalogItemQuery<TEntity, TDto>(Guid Id) : IQuery<TDto>
    where TEntity : class, IEntity;
