// <copyright file="SendArubaInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Sends an issued invoice to the SDI through Aruba; the transmitter of the SDI module owns the transactions, so the command is not
/// transactional.
/// </summary>
/// <param name="InvoiceId">The issued invoice.</param>
/// <param name="Queue">Whether the caller asked for the invoice to be queued; there is no job runner, so the invoice is always sent at once.</param>
public sealed record SendArubaInvoiceCommand(Guid InvoiceId, bool Queue) : ICommand<ArubaTransmissionDto>;
