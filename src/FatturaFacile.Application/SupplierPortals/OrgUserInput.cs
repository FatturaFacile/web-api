// <copyright file="OrgUserInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A colleague to invite.</summary>
/// <param name="Name">The name.</param>
/// <param name="Email">The sign-in address.</param>
/// <param name="OrgRole">The role.</param>
/// <param name="Locale">The language.</param>
public sealed record OrgUserInput(string? Name, string? Email, string? OrgRole, string? Locale);
