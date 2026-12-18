// <copyright file="RpBlockerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A reason why an employee does not fit a booking.</summary>
/// <param name="Code">The code the clients translate.</param>
/// <param name="SkillId">The skill concerned, null for a reason that is not about a skill.</param>
/// <param name="Params">The values of the message.</param>
public sealed record RpBlockerDto(string Code, Guid? SkillId, IReadOnlyDictionary<string, object?> Params);
