// <copyright file="RunWarning.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>A warning of a step-down computation (EMPTY_POOL, ZERO_DRIVER_TOTAL or CLOSED_RECEIVER_EXCLUDED).</summary>
/// <param name="Code">The code.</param>
/// <param name="StepOrder">The position of the step.</param>
/// <param name="SourceCenterId">The sending center of the step.</param>
/// <param name="Message">The message.</param>
public sealed record RunWarning(string Code, int StepOrder, Guid? SourceCenterId, string Message);
