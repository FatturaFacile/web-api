// <copyright file="GetRtiStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The statement of a counterparty, optionally as PDF.</summary>
public sealed record GetRtiStatementQuery(string CounterpartyType, Guid CounterpartyId, bool AsPdf) : IQuery<RtiStatementResultDto>;
