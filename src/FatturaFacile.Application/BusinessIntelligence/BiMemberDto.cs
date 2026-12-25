// <copyright file="BiMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A member of the company a record can be shared with.</summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The display name.</param>
public sealed record BiMemberDto(Guid Id, string Name);
