// <copyright file="SaveProductCategoryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.Categories;

/// <summary>
/// Creates a category ("POST /api/v1/catalog/categories") or updates the supplied fields of one
/// ("PUT|PATCH /api/v1/catalog/categories/{id}"), like Laravel "StoreProductCategoryRequest".
/// </summary>
/// <param name="Id">The category to update, or <see langword="null"/> to create one.</param>
public sealed record SaveProductCategoryCommand(Guid? Id = null) : ICommand<ProductCategoryDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the name (required on creation, at most 100 characters, unique per tenant).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the parent category; it must exist and cannot be the category itself.
    /// </summary>
    public Optional<Guid?> ParentId { get; init; }
}
