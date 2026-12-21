// <copyright file="ListMagicLinkInvoicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Lists customer invoices accessible via a portal magic-link token (GET /api/v1/portal/invoices/{token}).
/// </summary>
/// <param name="Token">The magic-link token.</param>
/// <param name="Grid">The grid query parameters.</param>
public sealed record ListMagicLinkInvoicesQuery(string Token, GridRequest Grid) : IRequest<GridResult<PortalInvoiceDto>>;
