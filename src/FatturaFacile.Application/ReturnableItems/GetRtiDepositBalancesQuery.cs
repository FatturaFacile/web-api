// <copyright file="GetRtiDepositBalancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The open deposits per counterparty, type and currency.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
public sealed record GetRtiDepositBalancesQuery(string? CounterpartyType, Guid? CounterpartyId) : IQuery<IReadOnlyList<RtiDepositBalanceDto>>;
