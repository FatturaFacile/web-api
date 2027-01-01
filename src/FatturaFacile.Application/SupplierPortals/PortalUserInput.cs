// <copyright file="PortalUserInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of an invitation.</summary>
/// <param name="Name">The name.</param>
/// <param name="Email">The address.</param>
/// <param name="OrgRole">The role.</param>
/// <param name="Locale">The language.</param>
public sealed record PortalUserInput(string? Name, string? Email, string? OrgRole, string? Locale);
