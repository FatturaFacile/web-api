// <copyright file="RoleFieldPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The visibility of a field.</summary>
/// <param name="Resource">The resource.</param>
/// <param name="Field">The field.</param>
/// <param name="Visibility">"visible", "masked" or "hidden".</param>
/// <param name="Kind">"amount" or "iban".</param>
public sealed record RoleFieldPolicyDto(string Resource, string Field, string Visibility, string Kind);
