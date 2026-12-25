// <copyright file="CustomsControlListRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>A decision of the control list with its error flags.</summary>
/// <param name="Id">The decision.</param>
/// <param name="Mrn">The movement reference number.</param>
/// <param name="Version">The version.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="Direction">The direction.</param>
/// <param name="DutyAmount">The duty.</param>
/// <param name="VatAmount">The VAT.</param>
/// <param name="Flags">What needs attention.</param>
public sealed record CustomsControlListRowDto(Guid Id, string Mrn, int Version, string DocumentType, string Direction, decimal DutyAmount, decimal VatAmount, IReadOnlyList<string> Flags);
