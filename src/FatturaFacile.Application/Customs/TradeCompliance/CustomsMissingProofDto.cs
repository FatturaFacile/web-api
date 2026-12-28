// <copyright file="CustomsMissingProofDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>An accepted export declaration whose export decision has not arrived.</summary>
/// <param name="DeclarationId">The declaration.</param>
/// <param name="TraderDeclarationNumber">Its number at the trader.</param>
/// <param name="Mrn">Its movement reference number.</param>
/// <param name="Invoices">The invoices it clears.</param>
public sealed record CustomsMissingProofDto(Guid DeclarationId, string TraderDeclarationNumber, string? Mrn, IReadOnlyList<CustomsLinkedInvoiceDto> Invoices);
