// <copyright file="TransmitInvoiceToSdiCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Sends a sales invoice to SDI through the channel of the tenant.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record TransmitInvoiceToSdiCommand(Guid InvoiceId) : ICommand<InvoiceSdiMetadataDto>;
