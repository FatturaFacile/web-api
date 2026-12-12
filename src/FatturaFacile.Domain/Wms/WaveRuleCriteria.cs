// <copyright file="WaveRuleCriteria.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// What a wave rule picks up.
/// </summary>
/// <param name="MinPriority">The lowest task priority.</param>
/// <param name="DueWithinHours">The due window, in hours.</param>
/// <param name="ReferencePrefix">The prefix of the task references.</param>
public sealed record WaveRuleCriteria(int? MinPriority, int? DueWithinHours, string? ReferencePrefix);
