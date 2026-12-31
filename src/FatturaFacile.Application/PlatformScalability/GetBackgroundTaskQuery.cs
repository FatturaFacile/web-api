// <copyright file="GetBackgroundTaskQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Reads one task of the user.</summary>
/// <param name="Id">The task.</param>
public sealed record GetBackgroundTaskQuery(Guid Id) : IRequest<BackgroundTaskDto>;
