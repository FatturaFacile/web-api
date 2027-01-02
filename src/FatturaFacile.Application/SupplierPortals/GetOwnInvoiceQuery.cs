// <copyright file="GetOwnInvoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>One invoice of the supplier of the session.</summary>
/// <param name="Bearer">The supplier session token.</param>
/// <param name="Id">The invoice.</param>
public sealed record GetOwnInvoiceQuery(string? Bearer, Guid Id) : IRequest<PortalInvoiceDetailDto>;
