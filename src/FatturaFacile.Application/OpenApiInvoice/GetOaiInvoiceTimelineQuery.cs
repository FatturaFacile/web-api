// <copyright file="GetOaiInvoiceTimelineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the status timeline of an invoice.</summary>
/// <param name="Id">The invoice.</param>
public sealed record GetOaiInvoiceTimelineQuery(Guid Id) : IRequest<IReadOnlyList<OaiInvoiceEventDto>>;
