// <copyright file="MaintainBackgroundTasksCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Fails abandoned tasks, removes expired ones and lists the pending ones.</summary>
public sealed record MaintainBackgroundTasksCommand : IRequest<IReadOnlyList<Guid>>, ITransactionalRequest;
