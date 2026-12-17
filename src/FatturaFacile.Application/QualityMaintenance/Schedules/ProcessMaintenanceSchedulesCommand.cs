// <copyright file="ProcessMaintenanceSchedulesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Schedules;

/// <summary>Opens the work orders of the due maintenance plans of the current tenant and reports the overdue calibrations.</summary>
/// <param name="DryRun">Whether to only report.</param>
public sealed record ProcessMaintenanceSchedulesCommand(bool DryRun) : ICommand<QmcScheduleSummaryDto>, ITransactionalRequest;
