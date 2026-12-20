// <copyright file="GetEbillRecipientByCustomerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Reads the latest subscription of a customer, whatever the biller.</summary>
/// <param name="CustomerId">The customer.</param>
public sealed record GetEbillRecipientByCustomerQuery(Guid CustomerId) : IRequest<EbillSubscriptionDto>;
