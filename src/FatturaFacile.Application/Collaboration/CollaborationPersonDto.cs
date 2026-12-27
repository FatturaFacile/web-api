// <copyright file="CollaborationPersonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>The author of a comment or the actor of an activity.</summary>
/// <param name="Id">The user, or null when pseudonymized.</param>
/// <param name="Name">The name.</param>
public sealed record CollaborationPersonDto(
    Guid? Id,
    string? Name);
