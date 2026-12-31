// <copyright file="SaveExportScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Creates or changes a recurring export.</summary>
/// <param name="Id">The schedule to change, or null to create one.</param>
/// <param name="Dataset">The dataset.</param>
/// <param name="Frequency">The frequency.</param>
/// <param name="Period">The period.</param>
/// <param name="IsActive">Whether it runs.</param>
public sealed record SaveExportScheduleCommand(Guid? Id, string? Dataset, string? Frequency, string? Period, bool? IsActive)
    : ICommand<DataExportScheduleDto>, ITransactionalRequest;
