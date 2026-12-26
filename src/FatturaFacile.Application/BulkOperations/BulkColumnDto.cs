// <copyright file="BulkColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A column of the file and its field.</summary>
/// <param name="Column">The header.</param>
/// <param name="Field">The mapped field.</param>
public sealed record BulkColumnDto(string Column, string? Field);
