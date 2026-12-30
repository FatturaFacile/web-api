// <copyright file="ListPublicInvoicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>A page of sales documents, newest first.</summary>
/// <param name="Status">draft, posted or cancelled.</param>
/// <param name="InvoiceType">standard, credit_note or proforma.</param>
/// <param name="PaymentStatus">unpaid, partial or paid.</param>
/// <param name="ClientId">The customer.</param>
/// <param name="Number">A part of the number.</param>
/// <param name="DateFrom">The first day.</param>
/// <param name="DateTo">The last day.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size, at most 200.</param>
public sealed record ListPublicInvoicesQuery(
    string? Status,
    string? InvoiceType,
    string? PaymentStatus,
    Guid? ClientId,
    string? Number,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    int? Page,
    int? PerPage) : IRequest<GridPagedResult<PublicInvoiceDto>>;
