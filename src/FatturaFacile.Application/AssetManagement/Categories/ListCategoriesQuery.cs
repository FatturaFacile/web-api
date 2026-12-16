// <copyright file="ListCategoriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>Lists the asset categories by code (at most 500).</summary>
public sealed record ListCategoriesQuery : IQuery<IReadOnlyList<AssetCategoryDto>>;
