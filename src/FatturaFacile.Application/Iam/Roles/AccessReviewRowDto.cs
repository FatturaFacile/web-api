// <copyright file="AccessReviewRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>One member of the access review.</summary>
/// <param name="UserId">The member.</param>
/// <param name="Name">The name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="Role">The role of the membership.</param>
/// <param name="AssignedRoles">The names of the assigned roles.</param>
/// <param name="LastLoginAt">The last activity of a session.</param>
/// <param name="Inactive">No activity in the last 90 days.</param>
public sealed record AccessReviewRowDto(Guid UserId, string Name, string Email, string Role, IReadOnlyList<string> AssignedRoles, DateTime? LastLoginAt, bool Inactive);
