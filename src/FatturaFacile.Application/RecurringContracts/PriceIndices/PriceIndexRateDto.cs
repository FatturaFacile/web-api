// <copyright file="PriceIndexRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.PriceIndices;

/// <summary>
/// A published price index value as the API returns it.
/// </summary>
/// <param name="Id">The rate.</param>
/// <param name="TenantId">The company.</param>
/// <param name="IndexType">The index.</param>
/// <param name="Period">The month ("yyyy-MM").</param>
/// <param name="IndexValue">The index value, a decimal string with four decimals.</param>
/// <param name="PublishedAt">The publication day.</param>
/// <param name="SourceReference">The source of the value.</param>
/// <param name="CreatedAt">When the rate was first stored.</param>
public sealed record PriceIndexRateDto(
    Guid Id,
    Guid? TenantId,
    string IndexType,
    string Period,
    string IndexValue,
    DateOnly? PublishedAt,
    string? SourceReference,
    DateTime? CreatedAt);
