// <copyright file="CreateExportJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Requests an export.</summary>
/// <param name="Dataset">The dataset.</param>
/// <param name="From">The first day (yyyy-MM-dd).</param>
/// <param name="To">The last day (yyyy-MM-dd).</param>
public sealed record CreateExportJobCommand(string? Dataset, string? From, string? To) : ICommand<ExportJobDto>, ITransactionalRequest;
