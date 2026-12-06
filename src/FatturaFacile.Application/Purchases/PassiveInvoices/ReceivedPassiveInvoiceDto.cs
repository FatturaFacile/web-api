// <copyright file="ReceivedPassiveInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.SupplierInvoices;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// A document of a received FatturaPA file as returned by the receive endpoint.
/// </summary>
/// <param name="Duplicate">Whether the document had been received before.</param>
/// <param name="Invoice">The registered document.</param>
public sealed record ReceivedPassiveInvoiceDto(bool Duplicate, PassiveInvoiceDto Invoice);
