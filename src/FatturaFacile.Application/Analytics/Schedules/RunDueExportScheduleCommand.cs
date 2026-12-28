// <copyright file="RunDueExportScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Runs a schedule if it is due.</summary>
/// <param name="Id">The schedule.</param>
public sealed record RunDueExportScheduleCommand(Guid Id) : ICommand<bool>;
