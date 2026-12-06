// <copyright file="SupplierCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// A supplier category inside a supplier (Laravel "SupplierCategoryResource").
/// </summary>
/// <param name="Id">The category.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="IsActive">Whether the category can still be assigned.</param>
public sealed record SupplierCategoryDto(Guid Id, string Code, string Name, string? Description, bool IsActive);
