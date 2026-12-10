// <copyright file="BillingPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// The contracts due for billing up to a day.
/// </summary>
/// <param name="CutoffDate">The day up to which contracts are due.</param>
/// <param name="TotalDue">The number of contracts due.</param>
/// <param name="Items">The contracts.</param>
public sealed record BillingPreviewDto(DateOnly CutoffDate, int TotalDue, IReadOnlyList<BillingPreviewItemDto> Items);
