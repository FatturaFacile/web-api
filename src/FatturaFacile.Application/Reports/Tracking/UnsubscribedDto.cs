// <copyright file="UnsubscribedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.Tracking;

/// <summary>
/// The answer to an unsubscription.
/// </summary>
/// <param name="Unsubscribed">Always true.</param>
/// <param name="PreferenceId">The preference that was switched off.</param>
public sealed record UnsubscribedDto(bool Unsubscribed, Guid PreferenceId);
