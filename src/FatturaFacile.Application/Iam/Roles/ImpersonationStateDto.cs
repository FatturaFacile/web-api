// <copyright file="ImpersonationStateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Whether the session impersonates another member.</summary>
/// <param name="Active">Whether impersonation is active.</param>
/// <param name="ActorId">The administrator behind it.</param>
/// <param name="ExpiresAt">When it ends.</param>
public sealed record ImpersonationStateDto(bool Active, Guid? ActorId, DateTime? ExpiresAt);
