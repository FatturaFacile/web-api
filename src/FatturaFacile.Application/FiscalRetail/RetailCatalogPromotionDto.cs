// <copyright file="RetailCatalogPromotionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A promotion that touches a product.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Type">The kind.</param>
public sealed record RetailCatalogPromotionDto(string Code, string Name, string Type);
