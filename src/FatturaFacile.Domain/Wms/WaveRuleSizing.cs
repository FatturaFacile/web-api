// <copyright file="WaveRuleSizing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The size bounds and the priority of a wave rule.
/// </summary>
/// <param name="MinTasks">The fewest tasks a wave needs.</param>
/// <param name="MaxTasks">The most tasks a wave takes.</param>
/// <param name="Priority">The priority of the rule.</param>
public sealed record WaveRuleSizing(int MinTasks, int MaxTasks, int Priority);
