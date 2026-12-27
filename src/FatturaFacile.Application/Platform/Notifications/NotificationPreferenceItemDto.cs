// <copyright file="NotificationPreferenceItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>One cell of the preference matrix.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Category">The category.</param>
/// <param name="Enabled">Whether it is received.</param>
/// <param name="Frequency">How often.</param>
/// <param name="IsMandatory">Whether it cannot be switched off.</param>
public sealed record NotificationPreferenceItemDto(string Channel, string Category, bool Enabled, string Frequency, bool IsMandatory);
