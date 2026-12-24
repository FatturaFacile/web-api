// <copyright file="CustomsLinkedInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>An invoice linked to a declaration.</summary>
/// <param name="Id">The invoice.</param>
/// <param name="InvoiceNumber">Its number.</param>
public sealed record CustomsLinkedInvoiceDto(Guid Id, string InvoiceNumber);
