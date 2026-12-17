// <copyright file="AutoLevelMrpRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>Levels the capacity of a run.</summary>
/// <param name="RunId">The run.</param>
/// <param name="SchedulingDirection">The direction; the one of the run by default.</param>
public sealed record AutoLevelMrpRunCommand(Guid RunId, string? SchedulingDirection) : ICommand<MrpAutoLevelDto>, ITransactionalRequest;
