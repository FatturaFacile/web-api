// <copyright file="CollaborationMentionableUserDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>A member that a comment can mention.</summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The name.</param>
/// <param name="Email">The e-mail address.</param>
public sealed record CollaborationMentionableUserDto(
    Guid Id,
    string Name,
    string Email);
