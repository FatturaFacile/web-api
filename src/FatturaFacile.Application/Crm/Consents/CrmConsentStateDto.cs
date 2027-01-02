// <copyright file="CrmConsentStateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>The consent in force for a channel and purpose.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="Status">Granted or withdrawn.</param>
/// <param name="CapturedAt">When it was given.</param>
/// <param name="Source">Where it came from.</param>
public sealed record CrmConsentStateDto(string Channel, string Purpose, string Status, DateTime CapturedAt, string Source);
