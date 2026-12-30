// <copyright file="CancelBackgroundTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Cancels a task of the user.</summary>
/// <param name="Id">The task.</param>
public sealed record CancelBackgroundTaskCommand(Guid Id) : IRequest<BackgroundTaskDto>, ITransactionalRequest;
