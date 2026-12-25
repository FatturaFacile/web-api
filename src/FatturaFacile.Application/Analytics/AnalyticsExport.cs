// <copyright file="AnalyticsExport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>A CSV file of the analytics module.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The bytes.</param>
/// <param name="Truncated">Whether the row cap was reached.</param>
/// <param name="RowCount">The rows of the file.</param>
public sealed record AnalyticsExport(string FileName, ReadOnlyMemory<byte> Content, bool Truncated = false, int RowCount = 0);
