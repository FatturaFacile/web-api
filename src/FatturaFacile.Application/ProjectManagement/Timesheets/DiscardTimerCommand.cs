// <copyright file="DiscardTimerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Throws the timer of the caller away without logging.</summary>
public sealed record DiscardTimerCommand : ICommand<Unit>, ITransactionalRequest;
