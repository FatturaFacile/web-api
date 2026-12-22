// <copyright file="ListPortalSessionTicketsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Lists support tickets belonging to the signed-in portal customer.
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
public sealed record ListPortalSessionTicketsQuery(string? BearerToken)
    : IRequest<IReadOnlyList<PortalTicketDto>>;
