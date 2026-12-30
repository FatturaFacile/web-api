// <copyright file="ImportSpreadsheetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Creates the valid rows of an upload.</summary>
/// <param name="Dataset">The dataset.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The content.</param>
/// <param name="Mapping">The target field to header mapping.</param>
/// <param name="DryRun">Whether to only check.</param>
public sealed record ImportSpreadsheetCommand(string? Dataset, string? FileName, ReadOnlyMemory<byte> Content, IReadOnlyDictionary<string, string> Mapping, bool DryRun)
    : ICommand<SpreadsheetImportResultDto>, ITransactionalRequest;
