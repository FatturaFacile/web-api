// <copyright file="TransmitInvoicesToSdiCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Sends several sales invoices to SDI, one at a time: one failure does not stop the others.
/// </summary>
/// <param name="InvoiceIds">The invoices, between one and one hundred different identifiers.</param>
public sealed record TransmitInvoicesToSdiCommand(IReadOnlyList<string>? InvoiceIds) : ICommand<SdiBulkResultDto>;
