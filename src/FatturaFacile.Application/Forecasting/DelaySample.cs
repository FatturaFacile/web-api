// <copyright file="DelaySample.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>One settled invoice of a customer.</summary>
/// <param name="DaysLate">The days between the due date and the last payment; negative when early.</param>
/// <param name="AgeDays">The days since the settlement.</param>
public sealed record DelaySample(int DaysLate, int AgeDays);
