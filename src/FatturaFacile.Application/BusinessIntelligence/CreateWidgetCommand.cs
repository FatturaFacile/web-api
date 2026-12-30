// <copyright file="CreateWidgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Adds a widget to a dashboard.</summary>
/// <param name="DashboardId">The dashboard.</param>
/// <param name="Input">The sent properties.</param>
public sealed record CreateWidgetCommand(Guid DashboardId, WidgetInput Input) : ICommand<WidgetDto>, ITransactionalRequest;
