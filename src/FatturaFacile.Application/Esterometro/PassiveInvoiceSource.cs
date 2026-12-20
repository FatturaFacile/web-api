// <copyright file="PassiveInvoiceSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Esterometro;

/// <summary>A supplier invoice with what a self-invoice takes from it: the supplier, its address and the lines.</summary>
/// <param name="Invoice">The supplier invoice.</param>
/// <param name="Supplier">The supplier contact, when it still exists.</param>
/// <param name="Address">The default address of the supplier.</param>
/// <param name="Lines">The lines of the invoice, in order.</param>
public sealed record PassiveInvoiceSource(PassiveInvoice Invoice, Contact? Supplier, ContactAddress? Address, IReadOnlyList<PassiveInvoiceLine> Lines);
