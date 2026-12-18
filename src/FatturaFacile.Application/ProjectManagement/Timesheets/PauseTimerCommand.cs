// <copyright file="PauseTimerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Pauses the timer of the caller.</summary>
public sealed record PauseTimerCommand : ICommand<TimerDto>, ITransactionalRequest;
