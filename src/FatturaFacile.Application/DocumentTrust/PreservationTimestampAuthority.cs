// <copyright file="PreservationTimestampAuthority.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The time stamp authority a company asked for.</summary>
/// <param name="Url">The https address of the authority.</param>
/// <param name="Username">The user name, when the authority asks for one.</param>
/// <param name="Password">The password, when the authority asks for one.</param>
public sealed record PreservationTimestampAuthority(string Url, string? Username, string? Password);
