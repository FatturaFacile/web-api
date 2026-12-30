// <copyright file="GroupPackageContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The rows of a package and their origin.</summary>
/// <param name="Source">internal, csv, xlsx or json.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Rows">The rows.</param>
public sealed record GroupPackageContent(string Source, string? FileName, IReadOnlyList<GroupPackageRow> Rows);
