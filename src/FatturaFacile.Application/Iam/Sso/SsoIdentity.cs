// <copyright file="SsoIdentity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// The identity asserted by a provider after its answer was cryptographically validated.
/// </summary>
/// <param name="Email">The verified e-mail address.</param>
/// <param name="Name">The display name, when asserted.</param>
/// <param name="Roles">The roles or groups asserted by the provider.</param>
public sealed record SsoIdentity(string Email, string? Name, IReadOnlyList<string> Roles);
