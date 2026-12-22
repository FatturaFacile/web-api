// <copyright file="ListMagicLinkTicketsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Lists customer support tickets accessible via a magic-link token.
/// </summary>
/// <param name="Token">The magic-link token.</param>
/// <param name="Page">The 1-based page number.</param>
public sealed record ListMagicLinkTicketsQuery(string Token, int Page = 1)
    : IRequest<GridPagedResult<PortalTicketDto>>;
