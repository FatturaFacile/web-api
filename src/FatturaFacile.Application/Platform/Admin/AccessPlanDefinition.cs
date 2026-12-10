// <copyright file="AccessPlanDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// A plan of the platform with its default limits on the people of a company.
/// </summary>
/// <param name="Code">The plan code.</param>
/// <param name="MaxUsers">The maximum number of active people, <see langword="null"/> for unlimited.</param>
/// <param name="MaxCustomRoles">The maximum number of custom roles, <see langword="null"/> for unlimited.</param>
public sealed record AccessPlanDefinition(string Code, int? MaxUsers, int? MaxCustomRoles);
