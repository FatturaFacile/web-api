// <copyright file="EvaluateAlertsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>Evaluates the early-warning conditions now: raises, refreshes and resolves the alerts and sends the notifications due.</summary>
public sealed record EvaluateAlertsCommand : ICommand<IReadOnlyList<LiquidityAlertDto>>, ITransactionalRequest;
