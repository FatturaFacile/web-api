// <copyright file="GetRtiDepositBalancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The open deposits per counterparty, type and currency.</summary>
public sealed record GetRtiDepositBalancesQuery(string? CounterpartyType, Guid? CounterpartyId) : IQuery<IReadOnlyList<RtiDepositBalanceDto>>;
