// <copyright file="F24DraftLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>A proposed line, not stored.</summary>
/// <param name="Section">The section.</param>
/// <param name="TaxCode">The code.</param>
/// <param name="InstitutionCode">The institution code.</param>
/// <param name="ReferenceNumber">The reference number.</param>
/// <param name="Installment">The installment.</param>
/// <param name="ReferencePeriod">The reference period.</param>
/// <param name="ReferencePeriodTo">The end of the period.</param>
/// <param name="ReferenceYear">The reference year.</param>
/// <param name="DebitAmount">The debit.</param>
/// <param name="CreditAmount">The credit.</param>
/// <param name="LineKind">The kind.</param>
/// <param name="SourceType">The source type.</param>
/// <param name="SourceId">The source.</param>
/// <param name="Description">What the line pays.</param>
public sealed record F24DraftLineDto(
    string Section,
    string TaxCode,
    string? InstitutionCode,
    string? ReferenceNumber,
    string? Installment,
    string? ReferencePeriod,
    string? ReferencePeriodTo,
    string? ReferenceYear,
    decimal DebitAmount,
    decimal CreditAmount,
    string LineKind,
    string? SourceType,
    Guid? SourceId,
    string Description);
