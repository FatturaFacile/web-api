// <copyright file="DeleteCalendarBindingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Removes a binding; the events already in the calendar stay.</summary>
/// <param name="Id">The binding.</param>
public sealed record DeleteCalendarBindingCommand(Guid Id) : IRequest<bool>;
