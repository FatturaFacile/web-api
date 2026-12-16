// <copyright file="AcknowledgeAlertCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>Takes charge of an open alert; an alert in another status is returned unchanged.</summary>
/// <param name="Id">The alert.</param>
public sealed record AcknowledgeAlertCommand(Guid Id) : ICommand<LiquidityAlertDto>, ITransactionalRequest;
