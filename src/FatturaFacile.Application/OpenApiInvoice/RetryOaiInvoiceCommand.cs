// <copyright file="RetryOaiInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Puts a failed transmission back in the queue.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="ConfirmNotDelivered">
/// Whether the caller checked at OpenAPI.com that the document is not there; required when the failure leaves it open.
/// </param>
public sealed record RetryOaiInvoiceCommand(Guid Id, bool? ConfirmNotDelivered) : IRequest<OaiInvoiceDto>;
