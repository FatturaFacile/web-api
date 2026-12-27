// <copyright file="CreateCalendarBindingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Binds a calendar of the linked account.</summary>
/// <param name="Input">The body.</param>
/// <param name="IdempotencyKey">The retry key.</param>
public sealed record CreateCalendarBindingCommand(CreateCalendarBindingInput Input, string? IdempotencyKey = null) : IRequest<CalendarBindingDto>, IIdempotentRequest;
