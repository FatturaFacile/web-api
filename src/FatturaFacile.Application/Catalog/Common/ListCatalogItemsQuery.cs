// <copyright file="ListCatalogItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Application.Catalog.Common;

/// <summary>
/// Lists every visible row of a lookup catalog ("GET /api/v1/catalog/...") in the order of a key.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <typeparam name="TDto">The response type.</typeparam>
/// <param name="OrderBy">The sort key.</param>
public sealed record ListCatalogItemsQuery<TEntity, TDto>(Expression<Func<TEntity, string>> OrderBy) : IQuery<IReadOnlyList<TDto>>
    where TEntity : class, IEntity;
