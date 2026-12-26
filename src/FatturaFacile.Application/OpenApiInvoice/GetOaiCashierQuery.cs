// <copyright file="GetOaiCashierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Shows a cashier.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetOaiCashierQuery(Guid Id) : IRequest<OaiCashierDto>;
