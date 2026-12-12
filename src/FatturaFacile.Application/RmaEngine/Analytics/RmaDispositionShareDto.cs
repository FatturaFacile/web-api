// <copyright file="RmaDispositionShareDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// The share of an inspection disposition in the returned units.
/// </summary>
/// <param name="Disposition">The disposition.</param>
/// <param name="Units">The returned units.</param>
/// <param name="SharePercent">The share, in percent.</param>
public sealed record RmaDispositionShareDto(string Disposition, decimal Units, decimal SharePercent);
