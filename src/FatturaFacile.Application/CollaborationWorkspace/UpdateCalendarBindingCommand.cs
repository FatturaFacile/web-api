// <copyright file="UpdateCalendarBindingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Changes the direction or the record kinds of a binding.</summary>
/// <param name="Id">The binding.</param>
/// <param name="Input">The body.</param>
public sealed record UpdateCalendarBindingCommand(Guid Id, UpdateCalendarBindingInput Input) : IRequest<CalendarBindingDto>;
