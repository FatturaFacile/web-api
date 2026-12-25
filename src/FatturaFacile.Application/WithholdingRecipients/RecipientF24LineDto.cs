// <copyright file="RecipientF24LineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>A line of the Modello F24 fed by a settlement.</summary>
/// <param name="TaxCode">The codice tributo.</param>
/// <param name="ReferenceMonth">The month, "MM".</param>
/// <param name="ReferenceYear">The tax year.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Section">The section, "erario" or "inps".</param>
public sealed record RecipientF24LineDto(string TaxCode, string ReferenceMonth, int ReferenceYear, decimal Amount, string Section);
