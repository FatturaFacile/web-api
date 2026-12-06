// <copyright file="SaveProductBrandCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.Brands;

/// <summary>
/// Creates a brand ("POST /api/v1/catalog/brands") or updates the supplied fields of one
/// ("PUT|PATCH /api/v1/catalog/brands/{id}"), like Laravel "StoreProductBrandRequest".
/// </summary>
/// <param name="Id">The brand to update, or <see langword="null"/> to create one.</param>
public sealed record SaveProductBrandCommand(Guid? Id = null) : ICommand<ProductBrandDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the name (required on creation, at most 100 characters, unique per tenant).
    /// </summary>
    public Optional<string?> Name { get; init; }
}
