// <copyright file="UpdateWidgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Changes the sent properties of a widget.</summary>
/// <param name="Id">The widget.</param>
/// <param name="Input">The sent properties.</param>
public sealed record UpdateWidgetCommand(Guid Id, WidgetInput Input) : ICommand<WidgetDto>, ITransactionalRequest;
