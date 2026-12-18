// <copyright file="RpRequirementInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A skill requirement as sent.</summary>
/// <param name="SkillId">The skill.</param>
/// <param name="MinLevel">The minimum proficiency, from 1 to 5.</param>
public sealed record RpRequirementInput(Optional<Guid?> SkillId, Optional<int?> MinLevel);
