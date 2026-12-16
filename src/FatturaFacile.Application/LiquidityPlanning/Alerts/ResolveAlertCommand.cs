// <copyright file="ResolveAlertCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>Resolves an alert; an alert already resolved is returned unchanged.</summary>
/// <param name="Id">The alert.</param>
public sealed record ResolveAlertCommand(Guid Id) : ICommand<LiquidityAlertDto>, ITransactionalRequest;
