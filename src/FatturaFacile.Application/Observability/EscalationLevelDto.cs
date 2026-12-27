// <copyright file="EscalationLevelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A level of the escalation policy.</summary>
/// <param name="Level">The level, from 1.</param>
/// <param name="Contact">Who is called.</param>
/// <param name="AfterMinutes">Minutes after which the level is reached.</param>
public sealed record EscalationLevelDto(int? Level, string? Contact, int? AfterMinutes);
