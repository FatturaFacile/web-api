// <copyright file="OncallDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The on-call rotation.</summary>
/// <param name="Rotation">The rotation rule.</param>
/// <param name="Timezone">The time zone of the rotation.</param>
/// <param name="Handoff">When the duty changes.</param>
/// <param name="Members">The members.</param>
public sealed record OncallDto(string? Rotation, string? Timezone, string? Handoff, IReadOnlyList<OncallMemberDto>? Members);
