// <copyright file="Lex398EntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>An entry of the register.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="EntryDate">The date.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="Counterparty">The counterparty.</param>
/// <param name="Description">The description.</param>
/// <param name="TaxableAmount">The taxable amount.</param>
/// <param name="VatRate">The VAT rate.</param>
/// <param name="VatAmount">The VAT amount.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="SourceType">manual or invoice.</param>
/// <param name="SourceId">The source document.</param>
/// <param name="CreatedAt">When it was recorded (UTC).</param>
public sealed record Lex398EntryDto(
    Guid Id,
    DateOnly EntryDate,
    string DocumentNumber,
    string? Counterparty,
    string? Description,
    decimal TaxableAmount,
    decimal? VatRate,
    decimal VatAmount,
    decimal TotalAmount,
    string SourceType,
    Guid? SourceId,
    DateTime? CreatedAt);
