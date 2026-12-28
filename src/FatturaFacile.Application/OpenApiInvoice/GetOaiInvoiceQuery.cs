// <copyright file="GetOaiInvoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Shows an invoice with its timeline.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetOaiInvoiceQuery(Guid Id) : IRequest<OaiInvoiceDto>;
