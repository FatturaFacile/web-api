// <copyright file="GetPortalInvoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Retrieves a single invoice belonging to the signed-in portal customer.
/// </summary>
/// <param name="BearerToken">The portal bearer session token.</param>
/// <param name="InvoiceId">The invoice identifier.</param>
public sealed record GetPortalInvoiceQuery(string? BearerToken, Guid InvoiceId) : IRequest<PortalInvoiceDto>;
