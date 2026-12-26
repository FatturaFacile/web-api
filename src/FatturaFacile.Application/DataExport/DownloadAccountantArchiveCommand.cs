// <copyright file="DownloadAccountantArchiveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Downloads the accountant archive of a period and records it.</summary>
/// <param name="From">The first day (yyyy-MM-dd).</param>
/// <param name="To">The last day (yyyy-MM-dd).</param>
public sealed record DownloadAccountantArchiveCommand(string? From, string? To) : ICommand<DataExportFile>, ITransactionalRequest;
