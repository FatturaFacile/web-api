// <copyright file="DownloadExportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The stored file of a run, asked with a signed link.</summary>
/// <param name="RunId">The run.</param>
/// <param name="Signature">The signature of the link.</param>
public sealed record DownloadExportQuery(Guid RunId, string? Signature) : IQuery<AnalyticsExport>;
