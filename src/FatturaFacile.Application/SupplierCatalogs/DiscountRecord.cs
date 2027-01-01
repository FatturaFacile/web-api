// <copyright file="DiscountRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>One line of a METEL discount file.</summary>
/// <param name="Code">The code.</param>
/// <param name="Description">The description.</param>
/// <param name="Discount1">The discount1.</param>
/// <param name="Discount2">The discount2.</param>
/// <param name="Discount3">The discount3.</param>
/// <param name="ValidFrom">The valid from.</param>
public sealed record DiscountRecord(string Code, string? Description, decimal Discount1, decimal Discount2, decimal Discount3, DateOnly? ValidFrom);
