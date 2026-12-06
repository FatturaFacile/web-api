// <copyright file="SupplierTermDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A cash-discount agreement with a supplier (Laravel "SupplierTermResource").
/// </summary>
/// <param name="Id">The agreement.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SkontoPercentage">The discount percentage, as a two-decimal text.</param>
/// <param name="SkontoDays">The days within which the discount applies.</param>
/// <param name="NetDays">The days of the net payment term.</param>
/// <param name="Clause">The payment clause the agreement was read from.</param>
/// <param name="Reference">The reference (a contract number).</param>
/// <param name="ValidFrom">The first day the agreement applies.</param>
/// <param name="ValidTo">The last day the agreement applies.</param>
/// <param name="IsActive">Whether the agreement is active.</param>
/// <param name="Notes">The notes.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record SupplierTermDto(
    Guid Id,
    Guid SupplierId,
    string SkontoPercentage,
    int SkontoDays,
    int? NetDays,
    string? Clause,
    string? Reference,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    bool IsActive,
    string? Notes);
