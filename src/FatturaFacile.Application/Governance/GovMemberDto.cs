// <copyright file="GovMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A member of the company for the pickers.</summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The name.</param>
/// <param name="Role">The role in the company.</param>
public sealed record GovMemberDto(Guid Id, string Name, string Role);
