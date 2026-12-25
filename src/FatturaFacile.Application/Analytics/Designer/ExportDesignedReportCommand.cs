// <copyright file="ExportDesignedReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Exports a saved report.</summary>
/// <param name="Id">The report.</param>
/// <param name="Format">The format.</param>
/// <param name="Locale">The regional locale.</param>
public sealed record ExportDesignedReportCommand(Guid Id, string? Format, string? Locale)
    : ICommand<AnalyticsExport>, ITransactionalRequest;
