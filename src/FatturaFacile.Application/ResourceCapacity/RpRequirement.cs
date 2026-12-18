// <copyright file="RpRequirement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A skill a booking needs at a minimum proficiency.</summary>
/// <param name="SkillId">The skill.</param>
/// <param name="MinLevel">The minimum proficiency, from 1 to 5.</param>
public sealed record RpRequirement(Guid SkillId, int MinLevel);
