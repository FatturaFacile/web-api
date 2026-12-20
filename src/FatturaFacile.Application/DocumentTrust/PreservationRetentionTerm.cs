// <copyright file="PreservationRetentionTerm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>How long a class of document is kept and where that comes from.</summary>
/// <param name="Years">The years.</param>
/// <param name="Source">Where the years come from, <see cref="PreservationRetention.SettingsSource"/> or <see cref="PreservationRetention.DefaultSource"/>.</param>
public sealed record PreservationRetentionTerm(int Years, string Source);
