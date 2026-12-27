// <copyright file="BundleManifestKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A customised key of a manifest.</summary>
/// <param name="Hash">The text hash.</param>
/// <param name="Created">The revision that added it.</param>
/// <param name="Touched">The revision that last changed it.</param>
public sealed record BundleManifestKey(string Hash, int Created, int Touched);
