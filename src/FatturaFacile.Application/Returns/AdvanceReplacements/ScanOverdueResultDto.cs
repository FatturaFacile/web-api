// <copyright file="ScanOverdueResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// The outcome of the scan of the late advance replacements.
/// </summary>
/// <param name="BilledCount">How many penalties were invoiced.</param>
public sealed record ScanOverdueResultDto(int BilledCount);
