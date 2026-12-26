// <copyright file="ProjectionReceivable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>An open receivable of a projection with its collection window.</summary>
/// <param name="Amount">The open amount.</param>
/// <param name="Earliest">The earliest plausible collection.</param>
/// <param name="Expected">The expected collection.</param>
/// <param name="Latest">The latest plausible collection.</param>
public sealed record ProjectionReceivable(decimal Amount, DateOnly Earliest, DateOnly Expected, DateOnly Latest);
