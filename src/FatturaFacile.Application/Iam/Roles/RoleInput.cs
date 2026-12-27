// <copyright file="RoleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The body of a new or changed role.</summary>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Permissions">The permissions.</param>
public sealed record RoleInput(string? Name, string? Description, IReadOnlyList<string>? Permissions);
