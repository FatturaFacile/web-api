// <copyright file="BundleManifestMark.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A revision of a manifest, or the removal of a key.</summary>
/// <param name="Revision">The revision.</param>
/// <param name="Time">The unix time.</param>
/// <param name="System">The system dictionary version.</param>
public sealed record BundleManifestMark(int Revision, long Time, string System);
