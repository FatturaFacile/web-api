// <copyright file="OverrideBundleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The new version of the bundle of a locale after a change.</summary>
/// <param name="VersionHash">The version hash.</param>
/// <param name="Etag">The quoted ETag.</param>
public sealed record OverrideBundleDto(string VersionHash, string Etag);
