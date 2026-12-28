// <copyright file="NotificationPreferenceChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>A change of one cell; only the given values change.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Category">The category.</param>
/// <param name="Enabled">Whether it is received.</param>
/// <param name="Frequency">How often.</param>
public sealed record NotificationPreferenceChange(string? Channel, string? Category, bool? Enabled, string? Frequency);
