// <copyright file="TranslationRealtimeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>How to receive live translation changes (SignalR).</summary>
/// <param name="Enabled">Whether live changes are pushed.</param>
/// <param name="HubUrl">The hub path.</param>
/// <param name="Channel">The group of the company.</param>
/// <param name="Event">The event name.</param>
public sealed record TranslationRealtimeDto(bool Enabled, string HubUrl, string Channel, string Event);
