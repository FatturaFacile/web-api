// <copyright file="SupplierCheckInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A verification as sent.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CheckType">The kind.</param>
/// <param name="Result">The result.</param>
/// <param name="CheckedAt">The day of the check.</param>
/// <param name="ValidUntil">The last day it holds.</param>
/// <param name="Notes">The notes.</param>
public sealed record SupplierCheckInput(Guid? SupplierId, string? CheckType, string? Result, DateOnly? CheckedAt, DateOnly? ValidUntil, string? Notes);
