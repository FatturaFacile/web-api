// <copyright file="ProcessWorkflowStepClockCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>Applies the clock to one pending step: automatic decision or timeout, else reminder and escalation.</summary>
/// <param name="StepId">The step.</param>
public sealed record ProcessWorkflowStepClockCommand(Guid StepId) : ICommand<bool>;
