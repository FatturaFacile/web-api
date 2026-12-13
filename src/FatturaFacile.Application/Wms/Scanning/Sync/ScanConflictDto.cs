// <copyright file="ScanConflictDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// Why an event was refused.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Message">The text.</param>
public sealed record ScanConflictDto(string Code, string Message);
