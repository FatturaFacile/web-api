// <copyright file="SendEbillInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Sends an issued invoice through the eBill network.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="IssuerId">The issuer, the default one when not given.</param>
public sealed record SendEbillInvoiceCommand(Guid InvoiceId, Guid? IssuerId) : IRequest<EbillTransmissionDto>;
