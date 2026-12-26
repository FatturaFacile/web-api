// <copyright file="ReadReportingFeedCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Reads a page of the reporting feed with an API key.</summary>
/// <param name="Token">The API key.</param>
/// <param name="Dataset">The dataset.</param>
/// <param name="From">The first day (yyyy-MM-dd).</param>
/// <param name="To">The last day (yyyy-MM-dd).</param>
/// <param name="Top">The page size.</param>
/// <param name="Skip">The rows to skip.</param>
public sealed record ReadReportingFeedCommand(string? Token, string Dataset, string? From, string? To, int Top, int Skip)
    : ICommand<ReportingFeedDto?>, ITransactionalRequest;
