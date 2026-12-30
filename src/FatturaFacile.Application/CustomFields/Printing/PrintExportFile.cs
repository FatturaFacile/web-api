// <copyright file="PrintExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>An exported template.</summary>
/// <param name="Envelope">The portable envelope.</param>
/// <param name="FileName">The name of the download.</param>
public sealed record PrintExportFile(JsonElement Envelope, string FileName);
