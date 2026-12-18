// <copyright file="ResumeTimerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Resumes the paused timer of the caller.</summary>
public sealed record ResumeTimerCommand : ICommand<TimerDto>, ITransactionalRequest;
