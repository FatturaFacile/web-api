// <copyright file="ListVatCodeOptionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>Lists the usable VAT codes of the company, by code.</summary>
public sealed record ListVatCodeOptionsQuery : IRequest<IReadOnlyList<VatCodeOptionDto>>;
