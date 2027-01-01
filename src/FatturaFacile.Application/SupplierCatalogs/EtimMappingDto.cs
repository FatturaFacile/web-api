// <copyright file="EtimMappingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>An ETIM mapping.</summary>
/// <param name="Id">The id.</param>
/// <param name="EtimClassCode">The etim class code.</param>
/// <param name="EtimVersion">The etim version.</param>
/// <param name="ProductCategoryId">The product category id.</param>
/// <param name="ProductCategoryName">The product category name.</param>
/// <param name="IsActive">The is active.</param>
/// <param name="CreatedAt">The created at.</param>
public sealed record EtimMappingDto(
    Guid Id,
    string EtimClassCode,
    string? EtimVersion,
    Guid ProductCategoryId,
    string? ProductCategoryName,
    bool IsActive,
    DateTime? CreatedAt);
