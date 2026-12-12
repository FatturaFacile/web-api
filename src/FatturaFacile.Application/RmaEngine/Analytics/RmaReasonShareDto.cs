// <copyright file="RmaReasonShareDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// The share of a return reason in the returned units.
/// </summary>
/// <param name="Reason">The reason.</param>
/// <param name="Units">The returned units.</param>
/// <param name="SharePercent">The share, in percent.</param>
public sealed record RmaReasonShareDto(string Reason, decimal Units, decimal SharePercent);
