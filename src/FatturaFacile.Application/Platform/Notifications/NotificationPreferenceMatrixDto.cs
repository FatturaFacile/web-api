// <copyright file="NotificationPreferenceMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The choices and the current choice of the user.</summary>
/// <param name="Channels">The channels.</param>
/// <param name="Categories">The categories.</param>
/// <param name="Frequencies">The frequencies.</param>
/// <param name="MandatoryCategories">The categories that cannot be switched off; the platform declares none.</param>
/// <param name="Preferences">One entry per channel and category.</param>
public sealed record NotificationPreferenceMatrixDto(
    IReadOnlyList<string> Channels,
    IReadOnlyList<string> Categories,
    IReadOnlyList<string> Frequencies,
    IReadOnlyList<string> MandatoryCategories,
    IReadOnlyList<NotificationPreferenceItemDto> Preferences);
