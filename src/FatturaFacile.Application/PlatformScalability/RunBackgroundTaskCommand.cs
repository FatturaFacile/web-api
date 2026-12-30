// <copyright file="RunBackgroundTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Runs one pending task of the active tenant.</summary>
/// <param name="Id">The task.</param>
public sealed record RunBackgroundTaskCommand(Guid Id) : IRequest<bool>;
