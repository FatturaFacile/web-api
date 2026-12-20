// <copyright file="ListEbillHubTransmissionsByInvoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Lists the transmissions of an invoice with their trail, newest first.</summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record ListEbillHubTransmissionsByInvoiceQuery(Guid InvoiceId) : IRequest<IReadOnlyList<EbillHubTransmissionDto>>;
