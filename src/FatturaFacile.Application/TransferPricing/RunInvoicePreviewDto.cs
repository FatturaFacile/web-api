// <copyright file="RunInvoicePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>An invoice an approval would issue.</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="RecipientName">The recipient.</param>
/// <param name="NetAmount">The net amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Items">The lines.</param>
public sealed record RunInvoicePreviewDto(Guid AgreementId, string? RecipientName, string NetAmount, string Currency, IReadOnlyList<RunInvoiceItemDto> Items);
