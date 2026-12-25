// <copyright file="SaveReportDefinitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>Creates or replaces a saved report.</summary>
/// <param name="Id">The report to replace; <see langword="null"/> to create one.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Kpis">The indicators.</param>
/// <param name="PeriodPreset">The period preset.</param>
/// <param name="FromDate">The first day of a custom period.</param>
/// <param name="ToDate">The last day of a custom period.</param>
/// <param name="Compare">The comparison.</param>
/// <param name="IsShared">Whether it is shared.</param>
public sealed record SaveReportDefinitionCommand(
    Guid? Id,
    string? Name,
    string? Description,
    IReadOnlyList<string>? Kpis,
    string? PeriodPreset,
    string? FromDate,
    string? ToDate,
    string? Compare,
    bool? IsShared)
    : ICommand<ReportDefinitionDto>, ITransactionalRequest;
