// <copyright file="ListPagoPaDebtPositionsByInvoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Lists the debt positions of an invoice, newest first.</summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record ListPagoPaDebtPositionsByInvoiceQuery(Guid InvoiceId) : IRequest<IReadOnlyList<PagoPaDebtPositionDto>>;
