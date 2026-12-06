// <copyright file="ReceivedPassiveInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// A document of a received FatturaPA file: registered now, or already received before.
/// </summary>
/// <param name="Invoice">The registered document.</param>
/// <param name="Duplicate">Whether the document had been received before.</param>
public sealed record ReceivedPassiveInvoice(PassiveInvoice Invoice, bool Duplicate);
