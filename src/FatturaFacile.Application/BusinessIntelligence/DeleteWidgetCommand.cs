// <copyright file="DeleteWidgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Removes a widget from its dashboard.</summary>
/// <param name="Id">The widget.</param>
public sealed record DeleteWidgetCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
