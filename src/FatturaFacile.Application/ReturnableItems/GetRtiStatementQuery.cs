// <copyright file="GetRtiStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The statement of a counterparty, optionally as PDF.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="AsPdf">The as pdf.</param>
public sealed record GetRtiStatementQuery(string CounterpartyType, Guid CounterpartyId, bool AsPdf) : IQuery<RtiStatementResultDto>;
