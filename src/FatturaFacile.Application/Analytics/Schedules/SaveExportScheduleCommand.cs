// <copyright file="SaveExportScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Creates or replaces a schedule.</summary>
/// <param name="Id">The schedule to replace, if any.</param>
/// <param name="Input">The request.</param>
public sealed record SaveExportScheduleCommand(Guid? Id, ExportScheduleInput Input) : ICommand<ExportScheduleOutcomeDto>, ITransactionalRequest;
