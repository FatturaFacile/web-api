// <copyright file="OncallMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A member of the on-call rotation.</summary>
/// <param name="Name">The name.</param>
/// <param name="Contact">How to reach them.</param>
public sealed record OncallMemberDto(string? Name, string? Contact);
