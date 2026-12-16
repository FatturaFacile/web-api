// <copyright file="GetCategoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>Reads an asset category.</summary>
/// <param name="Id">The category.</param>
public sealed record GetCategoryQuery(Guid Id) : IQuery<AssetCategoryDto>;
