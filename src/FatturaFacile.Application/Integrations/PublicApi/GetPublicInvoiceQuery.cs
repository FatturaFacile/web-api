// <copyright file="GetPublicInvoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>Gets one sales document with lines, instalments and SDI status.</summary>
/// <param name="Id">The document.</param>
public sealed record GetPublicInvoiceQuery(Guid Id) : IRequest<PublicInvoiceDetailDto>;
