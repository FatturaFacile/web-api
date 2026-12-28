// <copyright file="GetRetailTicketQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Gets a ticket.</summary>
/// <param name="Id">The sale.</param>
public sealed record GetRetailTicketQuery(Guid Id) : IRequest<RetailTicketDto>;
