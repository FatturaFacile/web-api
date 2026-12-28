// <copyright file="RetailCatalogCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A category of the catalogue.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
public sealed record RetailCatalogCategoryDto(Guid Id, string Name);
