// <copyright file="SendRtiStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Sends the statement and its portal link.</summary>
public sealed record SendRtiStatementCommand(string CounterpartyType, Guid CounterpartyId) : ICommand<RtiStatementSentDto>, ITransactionalRequest;
