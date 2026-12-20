// <copyright file="FindArubaRemoteInvoicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Searches the invoices Aruba keeps, whether or not they were copied to the company.</summary>
/// <param name="Search">The filters.</param>
public sealed record FindArubaRemoteInvoicesQuery(ArubaInvoiceSearch Search) : IRequest<ArubaRemotePage>;
