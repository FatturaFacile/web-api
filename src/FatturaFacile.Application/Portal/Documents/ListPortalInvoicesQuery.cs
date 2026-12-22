// <copyright file="ListPortalInvoicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Lists invoices belonging to the signed-in portal customer (proformas excluded).
/// </summary>
/// <param name="BearerToken">The portal bearer session token.</param>
/// <param name="Grid">The grid query parameters.</param>
/// <param name="PaymentStatus">Optional payment status filter.</param>
public sealed record ListPortalInvoicesQuery(
    string? BearerToken,
    GridRequest Grid,
    string? PaymentStatus = null) : IRequest<GridResult<PortalInvoiceDto>>;
