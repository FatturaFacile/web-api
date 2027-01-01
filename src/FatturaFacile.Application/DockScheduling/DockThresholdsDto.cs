// <copyright file="DockThresholdsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The minutes at which a visit turns warning and critical.</summary>
/// <param name="Warning">The warning.</param>
/// <param name="Critical">The critical.</param>
public sealed record DockThresholdsDto(
    int Warning, int Critical);
