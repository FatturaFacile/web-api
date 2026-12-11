// <copyright file="CreditNoteProposedLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// A line the credit note of a return would carry.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity credited.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="Natura">The VAT nature of a line without VAT.</param>
/// <param name="LineNet">The taxable amount of the line.</param>
/// <param name="LineVat">The VAT of the line.</param>
public sealed record CreditNoteProposedLineDto(Guid ProductId, string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate, string? Natura, decimal LineNet, decimal LineVat);
