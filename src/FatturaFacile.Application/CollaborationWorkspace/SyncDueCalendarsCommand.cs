// <copyright file="SyncDueCalendarsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Synchronises every binding of the active company (background run).</summary>
public sealed record SyncDueCalendarsCommand : IRequest<int>;
