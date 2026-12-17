// <copyright file="EightDTeamMember.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>A member of the 8D team.</summary>
/// <param name="UserId">The user.</param>
/// <param name="Role">The role in the team.</param>
public sealed record EightDTeamMember(Guid? UserId, string? Role);
