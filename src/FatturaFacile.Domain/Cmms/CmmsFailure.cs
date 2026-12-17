// <copyright file="CmmsFailure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Cmms;

/// <summary>A failure as the reliability figures see it.</summary>
/// <param name="FailedAt">When the asset failed.</param>
/// <param name="RestoredAt">When it was restored; still down when absent.</param>
/// <param name="StartedAt">When the repair started.</param>
/// <param name="CompletedAt">When the repair ended.</param>
public sealed record CmmsFailure(DateTime FailedAt, DateTime? RestoredAt, DateTime? StartedAt, DateTime? CompletedAt);
