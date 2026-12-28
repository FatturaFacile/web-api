// <copyright file="VatCodeOptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>A usable VAT code of the company, for a selection list.</summary>
/// <param name="Id">The code id, as the accounts refer to it.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The description.</param>
/// <param name="Rate">The rate in percent.</param>
public sealed record VatCodeOptionDto(Guid Id, string Code, string? Name, decimal Rate);
