// <copyright file="RecipientF24PreviewLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>A total of the monthly F24 by section, code and reference period.</summary>
/// <param name="Section">The section, "erario" or "inps".</param>
/// <param name="TaxCode">The codice tributo.</param>
/// <param name="ReferenceMonth">The month, "MM".</param>
/// <param name="ReferenceYear">The year.</param>
/// <param name="Amount">The debit amount.</param>
/// <param name="Settlements">The number of compensations summed.</param>
public sealed record RecipientF24PreviewLineDto(string Section, string TaxCode, string ReferenceMonth, int ReferenceYear, decimal Amount, int Settlements);
