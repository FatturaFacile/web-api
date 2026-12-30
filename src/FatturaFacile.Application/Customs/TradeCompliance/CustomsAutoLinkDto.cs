// <copyright file="CustomsAutoLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>The outcome of an automatic link.</summary>
/// <param name="Linked">The invoices linked now.</param>
public sealed record CustomsAutoLinkDto(int Linked);
