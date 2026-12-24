// <copyright file="CustomsDossierInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>The invoice that billed a dossier.</summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">Its number.</param>
/// <param name="TotalGross">Its gross total.</param>
public sealed record CustomsDossierInvoiceDto(Guid InvoiceId, string InvoiceNumber, decimal TotalGross);
