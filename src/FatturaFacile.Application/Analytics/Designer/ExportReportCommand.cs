// <copyright file="ExportReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Exports a report that is not saved.</summary>
/// <param name="Document">The definition.</param>
/// <param name="Format">The format.</param>
/// <param name="Locale">The regional locale.</param>
public sealed record ExportReportCommand(ReportDocument Document, string? Format, string? Locale)
    : ICommand<AnalyticsExport>, ITransactionalRequest;
