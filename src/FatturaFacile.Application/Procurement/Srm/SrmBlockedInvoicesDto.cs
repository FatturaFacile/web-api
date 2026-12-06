// <copyright file="SrmBlockedInvoicesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// The blocked invoice figures of the SRM dashboard.
/// </summary>
/// <param name="Count">The invoices whose current matching run blocks them.</param>
/// <param name="VarianceTotal">The sum of the absolute variances, with two decimals.</param>
/// <param name="Items">The five most recently blocked invoices.</param>
public sealed record SrmBlockedInvoicesDto(int Count, string VarianceTotal, IReadOnlyList<SrmBlockedInvoiceDto> Items);
