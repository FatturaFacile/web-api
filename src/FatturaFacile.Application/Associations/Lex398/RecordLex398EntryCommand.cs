// <copyright file="RecordLex398EntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Records commercial income by hand.</summary>
/// <param name="EntryDate">The date.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="Counterparty">The counterparty.</param>
/// <param name="Description">The description.</param>
/// <param name="TaxableAmount">The taxable amount.</param>
/// <param name="VatRate">The VAT rate.</param>
/// <param name="VatAmount">The VAT amount.</param>
public sealed record RecordLex398EntryCommand(
    DateOnly? EntryDate,
    string? DocumentNumber,
    string? Counterparty,
    string? Description,
    decimal? TaxableAmount,
    decimal? VatRate,
    decimal? VatAmount) : IRequest<Lex398EntryDto>;
