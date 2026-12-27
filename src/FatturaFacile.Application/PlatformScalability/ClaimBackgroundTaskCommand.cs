// <copyright file="ClaimBackgroundTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Claims a pending task of the active tenant within the concurrency quota.</summary>
/// <param name="Id">The task.</param>
public sealed record ClaimBackgroundTaskCommand(Guid Id) : IRequest<bool>;
