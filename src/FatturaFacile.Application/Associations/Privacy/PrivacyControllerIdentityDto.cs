// <copyright file="PrivacyControllerIdentityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>The identity of the controller or of the data protection officer.</summary>
/// <param name="Name">The name.</param>
/// <param name="Address">The address.</param>
/// <param name="Email">The email.</param>
public sealed record PrivacyControllerIdentityDto(string Name, string? Address, string? Email);
