// <copyright file="SyncCalendarBindingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Synchronises a binding of the member now.</summary>
/// <param name="Id">The binding.</param>
public sealed record SyncCalendarBindingCommand(Guid Id) : IRequest<CalendarSyncResultDto>;
