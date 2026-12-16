// <copyright file="DeleteScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Deletes a step-down schedule and its steps (soft delete).</summary>
/// <param name="Id">The schedule.</param>
public sealed record DeleteScheduleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
