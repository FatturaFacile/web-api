// <copyright file="ListRetailCashMovementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Gets the drawer of a session.</summary>
/// <param name="SessionId">The session.</param>
public sealed record ListRetailCashMovementsQuery(Guid SessionId) : IRequest<RetailCashDrawerDto>;
