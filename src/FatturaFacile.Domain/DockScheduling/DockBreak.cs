// <copyright file="DockBreak.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>A pause inside the opening hours of a day ("HH:mm").</summary>
/// <param name="Start">The start.</param>
/// <param name="End">The end.</param>
public sealed record DockBreak(string Start, string End);
