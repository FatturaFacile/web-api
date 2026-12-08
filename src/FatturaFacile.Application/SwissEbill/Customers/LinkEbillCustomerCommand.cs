// <copyright file="LinkEbillCustomerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// Links a customer to a participant of the directory.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="ParticipantId">The participant id.</param>
public sealed record LinkEbillCustomerCommand(Guid CustomerId, string? ParticipantId) : IRequest<EbillCustomerLinkDto>;
