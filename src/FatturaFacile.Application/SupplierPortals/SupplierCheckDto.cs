// <copyright file="SupplierCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A recorded verification.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CheckType">The kind.</param>
/// <param name="Result">pending, passed or failed.</param>
/// <param name="CheckedAt">The day of the check.</param>
/// <param name="ValidUntil">The last day it holds.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">Recording time.</param>
public sealed record SupplierCheckDto(Guid Id, Guid SupplierId, string CheckType, string Result, DateOnly? CheckedAt, DateOnly? ValidUntil, string? Notes, DateTime? CreatedAt);
