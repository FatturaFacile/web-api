// <copyright file="FailBackgroundTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Records the failure of a running task.</summary>
/// <param name="Id">The task.</param>
/// <param name="Code">The failure code.</param>
/// <param name="Message">The failure message.</param>
public sealed record FailBackgroundTaskCommand(Guid Id, string Code, string Message) : IRequest<bool>, ITransactionalRequest;
