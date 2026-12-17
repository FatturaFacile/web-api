// <copyright file="XbarRPoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quality;

/// <summary>One subgroup of an X-bar / R chart.</summary>
/// <param name="Key">The subgroup.</param>
/// <param name="N">The number of values.</param>
/// <param name="Mean">The mean.</param>
/// <param name="Range">The range.</param>
/// <param name="OutOfControl">Whether the mean is outside the control limits.</param>
/// <param name="OutOfSpec">Whether the mean is outside the specification limits.</param>
public sealed record XbarRPoint(Guid Key, int N, decimal Mean, decimal Range, bool OutOfControl, bool OutOfSpec);
