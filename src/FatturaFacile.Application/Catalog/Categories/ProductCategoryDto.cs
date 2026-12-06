// <copyright file="ProductCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Catalog.Categories;

/// <summary>
/// A product category as exposed by the API: the stored attributes without "deleted_at" (Laravel "CatalogResource").
/// </summary>
/// <param name="Id">The category identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="ParentId">The parent category.</param>
/// <param name="Name">The name.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
public sealed record ProductCategoryDto(
    Guid Id,
    Guid? TenantId,
    Guid? ParentId,
    string Name,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy);
