// <copyright file="CustomsStatisticsRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>The totals of a month, direction and document type.</summary>
/// <param name="Month">The month as yyyy-MM.</param>
/// <param name="Direction">The direction.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="Decisions">The number of decisions.</param>
/// <param name="DutyTotal">The duty.</param>
/// <param name="VatTotal">The VAT.</param>
public sealed record CustomsStatisticsRowDto(string Month, string Direction, string DocumentType, int Decisions, decimal DutyTotal, decimal VatTotal);
