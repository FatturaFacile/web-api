// <copyright file="CustomsControlListSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>The totals of a control list.</summary>
/// <param name="Decisions">The decisions.</param>
/// <param name="WithFlags">Those with a flag.</param>
/// <param name="DutyTotal">The duty.</param>
/// <param name="VatTotal">The VAT.</param>
public sealed record CustomsControlListSummaryDto(int Decisions, int WithFlags, decimal DutyTotal, decimal VatTotal);
