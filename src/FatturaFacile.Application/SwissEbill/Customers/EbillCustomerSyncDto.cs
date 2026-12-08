// <copyright file="EbillCustomerSyncDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Gateways;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// The outcome of a verification.
/// </summary>
/// <param name="Customer">The updated customer.</param>
/// <param name="Participant">The matched directory entry.</param>
public sealed record EbillCustomerSyncDto(EbillCustomerDto Customer, ParticipantRecord? Participant);
