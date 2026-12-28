// <copyright file="TeleworkDayInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>The kind entered for a day.</summary>
/// <param name="Date">The day.</param>
/// <param name="Kind">The kind, see <see cref="TeleworkDayKinds"/>.</param>
public sealed record TeleworkDayInput(DateOnly? Date, string? Kind);
