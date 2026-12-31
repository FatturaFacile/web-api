// <copyright file="PreviewSpreadsheetImportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Reads the headers and first rows of an upload; nothing is stored.</summary>
/// <param name="Dataset">The dataset.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The content.</param>
/// <param name="HasMapping">Whether the request carries a mapping, which a preview refuses.</param>
public sealed record PreviewSpreadsheetImportQuery(string? Dataset, string? FileName, ReadOnlyMemory<byte> Content, bool HasMapping) : IRequest<SpreadsheetImportPreviewDto>;
