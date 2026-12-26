// <copyright file="ProjectionPayment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>A certain movement of a projection.</summary>
/// <param name="Amount">The amount.</param>
/// <param name="Date">The day.</param>
/// <param name="IsInflow">Whether the money comes in.</param>
public sealed record ProjectionPayment(decimal Amount, DateOnly Date, bool IsInflow = false);
