// <copyright file="RunExportScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Runs a schedule now. It saves as it goes, so it has no transaction of its own.</summary>
/// <param name="Id">The schedule.</param>
public sealed record RunExportScheduleCommand(Guid Id) : ICommand<ExportScheduleDto>;
